using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocTruyen.Controllers.Api
{
    [Route("api/transactions")]
    [ApiController]
    public class TransactionApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransactionApiController(AppDbContext context)
        {
            _context = context;
        }

        private async Task<bool> IsAdminUserAsync()
        {
            var user = HttpContext.User;
            if (user?.Identity == null || !user.Identity.IsAuthenticated)
            {
                var authResult = await Microsoft.AspNetCore.Authentication.AuthenticationHttpContextExtensions.AuthenticateAsync(HttpContext, Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme);
                if (authResult.Succeeded && authResult.Principal != null)
                {
                    user = authResult.Principal;
                }
            }

            var levelClaim = user?.FindFirst("Level")?.Value;
            return int.TryParse(levelClaim, out var level) && level >= 2;
        }

        [Authorize]
        [HttpGet("admin")]
        public async Task<IActionResult> GetTransactionsAdmin([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string q = "", [FromQuery] byte? status = null)
        {
            if (!await IsAdminUserAsync()) return Forbid();

            var query = _context.Transactions.Include(t => t.User)
                .Where(t => t.LoaiGD != null && t.LoaiGD.StartsWith("RECHARGE")); // All deposits

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(t => t.User != null && t.User.TaiKhoan != null && t.User.TaiKhoan.Contains(q));
            }
            if (status.HasValue)
            {
                query = query.Where(t => t.TrangThai == status.Value);
            }

            var totalItems = await query.CountAsync();
            var items = await query
                .OrderByDescending(t => t.TaoLuc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.Id,
                    t.UserId,
                    Username = t.User != null ? t.User.TaiKhoan : "Người dùng ẩn",
                    t.SoTien,
                    t.TrangThai,
                    t.TaoLuc,
                    t.LoaiGD
                })
                .ToListAsync();

            return Ok(new
            {
                TotalItems = totalItems,
                Page = page,
                PageSize = pageSize,
                Data = items
            });
        }

        [Authorize]
        [HttpPost("admin/approve/{id}")]
        public async Task<IActionResult> ApproveTransaction(int id)
        {
            if (!await IsAdminUserAsync()) return Forbid();

            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var tx = await _context.Transactions.FindAsync(id);
                    if (tx == null) return NotFound(new { Message = "Không tìm thấy giao dịch." });
                    if (tx.TrangThai != 0) return BadRequest(new { Message = "Giao dịch không ở trạng thái Chờ duyệt." });

                    // Update Transaction
                    tx.TrangThai = 1;

                    // Update Wallet
                    var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == tx.UserId);
                    if (wallet == null)
                    {
                        wallet = new Wallet { UserId = tx.UserId, SoDu = tx.SoTien, CapNhatLuc = DateTime.Now };
                        _context.Wallets.Add(wallet);
                    }
                    else
                    {
                        wallet.SoDu += tx.SoTien;
                        wallet.CapNhatLuc = DateTime.Now;
                    }

                    // Add Notification
                    var notif = new Notification
                    {
                        UserId = tx.UserId,
                        TieuDe = "Nạp Coin thành công",
                        NoiDung = $"Yêu cầu nạp {tx.SoTien:N0} Coin của bạn đã được phê duyệt.",
                        DaDoc = false,
                        TaoLuc = DateTime.Now
                    };
                    _context.Notifications.Add(notif);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return Ok(new { Message = "Đã duyệt giao dịch thành công." });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, new { Message = "Lỗi khi duyệt", Error = ex.Message });
                }
            });
        }

        [Authorize]
        [HttpPost("admin/reject/{id}")]
        public async Task<IActionResult> RejectTransaction(int id)
        {
            if (!await IsAdminUserAsync()) return Forbid();

            try
            {
                var tx = await _context.Transactions.FindAsync(id);
                if (tx == null) return NotFound(new { Message = "Không tìm thấy giao dịch." });
                if (tx.TrangThai != 0) return BadRequest(new { Message = "Giao dịch không ở trạng thái Chờ duyệt." });

                tx.TrangThai = 2; // Failed / Rejected

                // Add Notification
                var notif = new Notification
                {
                    UserId = tx.UserId,
                    TieuDe = "Nạp Coin thất bại",
                    NoiDung = $"Yêu cầu nạp {tx.SoTien:N0} Coin của bạn đã bị từ chối.",
                    DaDoc = false,
                    TaoLuc = DateTime.Now
                };
                _context.Notifications.Add(notif);

                await _context.SaveChangesAsync();
                return Ok(new { Message = "Đã từ chối giao dịch." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi", Error = ex.Message });
            }
        }

        public class ManualTopupDto
        {
            public int UserId { get; set; }
            public decimal Amount { get; set; }
        }

        [Authorize]
        [HttpPost("admin/manual-topup")]
        public async Task<IActionResult> ManualTopup([FromBody] ManualTopupDto dto)
        {
            if (!await IsAdminUserAsync()) return Forbid();
            if (dto.Amount <= 0) return BadRequest(new { Message = "Số tiền phải lớn hơn 0." });

            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
                    if (!userExists) return NotFound(new { Message = "Người dùng không tồn tại." });

                    // Create Transaction
                    var tx = new Transaction
                    {
                        UserId = dto.UserId,
                        SoTien = dto.Amount,
                        LoaiGD = "RECHARGE",
                        TrangThai = 1,
                        TaoLuc = DateTime.Now
                    };
                    _context.Transactions.Add(tx);

                    // Update Wallet
                    var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == dto.UserId);
                    if (wallet == null)
                    {
                        wallet = new Wallet { UserId = dto.UserId, SoDu = dto.Amount, CapNhatLuc = DateTime.Now };
                        _context.Wallets.Add(wallet);
                    }
                    else
                    {
                        wallet.SoDu += dto.Amount;
                        wallet.CapNhatLuc = DateTime.Now;
                    }

                    // Notify User
                    var notif = new Notification
                    {
                        UserId = dto.UserId,
                        TieuDe = "Hệ thống tặng Coin",
                        NoiDung = $"Bạn đã được hệ thống cộng thêm {dto.Amount:N0} Coin vào tài khoản.",
                        DaDoc = false,
                        TaoLuc = DateTime.Now
                    };
                    _context.Notifications.Add(notif);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return Ok(new { Message = $"Đã nạp {dto.Amount:N0} Coin vào tài khoản của User #{dto.UserId}." });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, new { Message = "Lỗi khi nạp tiền", Error = ex.Message });
                }
            });
        }
    }
}
