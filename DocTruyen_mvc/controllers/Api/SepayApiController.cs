using DocTruyen.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocTruyen.Controllers.Api
{
    [Route("api/sepay")]
    [ApiController]
    [AllowAnonymous] // Webhook từ SePay không có JWT token, phải bỏ qua auth
    public class SepayApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        private const string SEPAY_API_TOKEN = "OQ1Y7G6N1ASJU2VH6KI8UJPIVK8QB5XQ95RYOIH2YQVDSGLMXNCCBEERLOE0UNKN";

        public SepayApiController(AppDbContext context)
        {
            _context = context;
        }

        // Test endpoint - mở trình duyệt vào /api/sepay/ping để kiểm tra ngrok vẫn hoạt động
        [HttpGet("ping")]
        public IActionResult Ping() => Ok(new { ok = true, time = DateTime.Now.ToString("HH:mm:ss"), msg = "SePay endpoint is alive" });

        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook([FromBody] SepayWebhookDto payload)
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            Console.WriteLine($"[SePay] Auth: {authHeader}");
            Console.WriteLine($"[SePay] Content: {payload?.content}");
            Console.WriteLine($"[SePay] Amount: {payload?.transferAmount}");
            Console.WriteLine($"[SePay] Type: {payload?.transferType}");

            // Nếu SePay gửi token thì kiểm tra, nếu dùng No_Authen thì bỏ qua
            if (!string.IsNullOrEmpty(authHeader) && !authHeader.Contains(SEPAY_API_TOKEN))
            {
                Console.WriteLine($"[SePay] INVALID TOKEN: {authHeader}");
                return Unauthorized(new { success = false, message = "Invalid API Token" });
            }

            // Chỉ xử lý giao dịch nhận tiền vào
            if (payload?.transferType != "in")
                return Ok(new { success = true, message = "Skip - not inbound" });

            // Tìm ID giao dịch từ nội dung "NAP [ID]"
            string content = (payload.content ?? "").ToUpper();
            Console.WriteLine($"[SePay] Uppercase content: {content}");

            if (!content.Contains("NAP"))
                return Ok(new { success = true, message = "No NAP keyword found" });

            int transactionId = 0;
            var parts = content.Split(new[] { ' ', '\t', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i] == "NAP" && i + 1 < parts.Length)
                {
                    int.TryParse(parts[i + 1], out transactionId);
                    break;
                }
            }

            // Thử viết liền: NAP5, NAP05...
            if (transactionId <= 0)
            {
                var napPart = parts.FirstOrDefault(p => p.StartsWith("NAP") && p.Length > 3);
                if (napPart != null)
                    int.TryParse(napPart.Substring(3), out transactionId);
            }

            Console.WriteLine($"[SePay] Transaction ID parsed: {transactionId}");

            if (transactionId <= 0)
                return Ok(new { success = true, message = "Could not parse transaction ID" });

            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                using var dbTx = await _context.Database.BeginTransactionAsync();
                try
                {
                    var tx = await _context.Transactions.FindAsync(transactionId);
                    if (tx == null || tx.TrangThai != 0)
                    {
                        Console.WriteLine($"[SePay] TX {transactionId} not found or already processed");
                        return Ok(new { success = true, message = "Transaction not found or already processed" });
                    }

                    decimal actualAmount = payload.transferAmount;
                    tx.TrangThai = 1;
                    tx.SoTien = actualAmount;

                    var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == tx.UserId);
                    if (wallet == null)
                    {
                        wallet = new Models.Wallet { UserId = tx.UserId, SoDu = actualAmount, CapNhatLuc = DateTime.Now };
                        _context.Wallets.Add(wallet);
                    }
                    else
                    {
                        wallet.SoDu += actualAmount;
                        wallet.CapNhatLuc = DateTime.Now;
                    }

                    _context.Notifications.Add(new Models.Notification
                    {
                        UserId = tx.UserId,
                        TieuDe = "Nạp tiền tự động thành công",
                        NoiDung = $"Hệ thống đã nhận {actualAmount:N0}đ qua ngân hàng. Số dư đã được cộng.",
                        DaDoc = false,
                        TaoLuc = DateTime.Now
                    });

                    await _context.SaveChangesAsync();
                    await dbTx.CommitAsync();

                    Console.WriteLine($"[SePay] SUCCESS: TX {transactionId} confirmed +{actualAmount}");
                    return Ok(new { success = true, message = "Payment confirmed" });
                }
                catch (Exception ex)
                {
                    await dbTx.RollbackAsync();
                    Console.WriteLine($"[SePay] ERROR: {ex.Message}");
                    return StatusCode(500, new { success = false, error = ex.Message });
                }
            });
        }
    }

    public class SepayWebhookDto
    {
        public int id { get; set; }
        public string? gateway { get; set; }
        public string? transactionDate { get; set; }
        public string? accountNumber { get; set; }
        public string? code { get; set; }
        public string? content { get; set; }
        public string? transferType { get; set; }
        public decimal transferAmount { get; set; }
        public decimal accumulated { get; set; }
        public string? referenceCode { get; set; }
        public string? description { get; set; }
    }
}
