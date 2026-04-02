using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DocTruyen.Controllers.Api
{
    [Route("api/wallet")]
    [ApiController]
    public class WalletApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WalletApiController(AppDbContext context)
        {
            _context = context;
        }

        private int? GetCurrentUserId()
        {
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            if (string.IsNullOrEmpty(token) && Request.Cookies.TryGetValue("authToken", out var cookieToken))
                token = cookieToken;
            if (string.IsNullOrEmpty(token)) return null;
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                var idClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "nameid" || c.Type == "sub");
                if (idClaim != null && int.TryParse(idClaim.Value, out var id)) return id;
            }
            catch { }
            return null;
        }

        // GET /api/wallet
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized(new { message = "Vui lòng đăng nhập" });

            var wallet = await _context.Wallets.AsNoTracking()
                .FirstOrDefaultAsync(w => w.UserId == userId.Value);

            var transactions = await _context.Transactions
                .AsNoTracking()
                .Where(t => t.UserId == userId.Value)
                .OrderByDescending(t => t.TaoLuc)
                .Take(20)
                .Select(t => new
                {
                    t.Id,
                    Amount = t.SoTien,
                    Type = t.LoaiGD,
                    Status = t.TrangThai,
                    TaoLuc = t.TaoLuc
                })
                .ToListAsync();

            return Ok(new
            {
                balance = wallet?.SoDu ?? 0,
                updatedAt = wallet?.CapNhatLuc,
                transactions
            });
        }

        // POST /api/wallet/recharge
        [HttpPost("recharge")]
        public async Task<IActionResult> Recharge([FromBody] RechargeDto dto)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized(new { message = "Vui lòng đăng nhập" });

            if (dto.Amount <= 0)
                return BadRequest(new { message = "Số tiền nạp phải lớn hơn 0" });

            // Get or create wallet
            var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId.Value);
            if (wallet == null)
            {
                wallet = new Wallet { UserId = userId.Value, SoDu = 0, CapNhatLuc = DateTime.Now };
                _context.Wallets.Add(wallet);
            }

            // DO NOT update Wallet balance yet. Admin must approve the transaction first for real money transfers.

            string methodSuffix = string.IsNullOrEmpty(dto.PaymentMethod) ? "" : "_" + dto.PaymentMethod.ToUpper();

            // Record transaction as Pending (TrangThai = 0)
            var newTx = new Transaction
            {
                UserId = userId.Value,
                SoTien = dto.Amount,
                LoaiGD = "RECHARGE" + methodSuffix,
                TrangThai = 0, // 0 = Chờ duyệt
                TaoLuc = DateTime.Now
            };
            _context.Transactions.Add(newTx);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Đã khởi tạo giao dịch",
                transactionId = newTx.Id,
                amount = newTx.SoTien
            });
        }

        // POST /api/wallet/purchase-chapter/{chapId}
        [HttpPost("purchase-chapter/{chapId}")]
        public async Task<IActionResult> PurchaseChapter(int chapId)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized(new { message = "Vui lòng đăng nhập" });

            var chap = await _context.Chap.FirstOrDefaultAsync(c => c.Id == chapId);
            if (chap == null) return NotFound(new { message = "Không tìm thấy chương" });

            if (chap.GiaTien <= 0) return BadRequest(new { message = "Chương này miễn phí" });

            // Check if already purchased
            var alreadyPurchased = await _context.PurchasedChapters
                .AnyAsync(p => p.UserId == userId.Value && p.ChapId == chapId);
            if (alreadyPurchased) return Ok(new { message = "Bạn đã mua chương này rồi" });

            var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId.Value);
            if (wallet == null || wallet.SoDu < chap.GiaTien)
                return BadRequest(new { message = "Số dư không đủ, vui lòng nạp thêm coin" });

            // Deduct balance
            wallet.SoDu -= chap.GiaTien;
            wallet.CapNhatLuc = DateTime.Now;

            // Record transaction
            _context.Transactions.Add(new Transaction
            {
                UserId = userId.Value,
                SoTien = -chap.GiaTien, // Negative for spending
                LoaiGD = "PURCHASE",
                TrangThai = 1,
                TaoLuc = DateTime.Now
            });

            // Record purchased chapter
            _context.PurchasedChapters.Add(new PurchasedChapter
            {
                UserId = userId.Value,
                ChapId = chapId,
                GiaMua = chap.GiaTien,
                MuaLuc = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Mở khóa chương thành công!",
                balance = wallet.SoDu
            });
        }
        // GET /api/wallet/check-status/{id}
        [HttpGet("check-status/{id}")]
        public async Task<IActionResult> CheckStatus(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized(new { message = "Vui lòng đăng nhập" });

            var tx = await _context.Transactions
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId.Value);

            if (tx == null) return NotFound();

            var wallet = await _context.Wallets.AsNoTracking().FirstOrDefaultAsync(w => w.UserId == userId.Value);

            return Ok(new
            {
                status = tx.TrangThai,
                balance = wallet?.SoDu ?? 0
            });
        }
    }

    public class RechargeDto
    {
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }
    }
}
