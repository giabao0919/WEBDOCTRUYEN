using Microsoft.AspNetCore.Authorization;
using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DocTruyen.Controllers.Api
{
    [Route("api/notifications")]
    [ApiController]
    public class NotificationsApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotificationsApiController(AppDbContext context)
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

        // GET /api/notifications
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized(new { message = "Vui lòng đăng nhập" });

            var notifications = await _context.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId.Value)
                .OrderByDescending(n => n.TaoLuc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(n => new
                {
                    n.Id,
                    TieuDe = n.TieuDe,
                    NoiDung = n.NoiDung,
                    // Backward compatibility for old JS
                    title = n.TieuDe,
                    message = n.NoiDung,
                    link = n.LienKet,
                    DaDoc = n.DaDoc,
                    TaoLuc = n.TaoLuc,
                    LienKet = n.LienKet
                })
                .ToListAsync();

            var unreadCount = await _context.Notifications
                .CountAsync(n => n.UserId == userId.Value && !n.DaDoc);

            return Ok(new { notifications, unreadCount });
        }

        // --- Admin Methods (Merged from old singular controller) ---

        private async Task<bool> IsAdminUserAsync()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return false;
            var user = await _context.Users.FindAsync(userId.Value);
            return user?.CapDo >= 2 || user?.TaiKhoan?.ToLower() == "admin";
        }

        [Authorize]
        [HttpGet("admin")]
        public async Task<IActionResult> GetNotificationsAdmin([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string q = "")
        {
            if (!await IsAdminUserAsync()) return Forbid();

            var query = _context.Notifications.Include(n => n.User).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(n => n.TieuDe.Contains(q) || n.NoiDung.Contains(q) || (n.User != null && n.User.TaiKhoan != null && n.User.TaiKhoan.Contains(q)));
            }

            var totalItems = await query.CountAsync();
            var items = await query
                .OrderByDescending(n => n.TaoLuc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(n => new
                {
                    n.Id,
                    n.UserId,
                    Username = n.User != null ? n.User.TaiKhoan : "Hệ thống / Đã xóa",
                    n.TieuDe,
                    n.NoiDung,
                    n.LienKet,
                    n.DaDoc,
                    n.TaoLuc
                })
                .ToListAsync();

            return Ok(new { TotalItems = totalItems, Page = page, PageSize = pageSize, Data = items });
        }

        public class NotificationDto
        {
            public int? UserId { get; set; }
            public string TieuDe { get; set; } = string.Empty;
            public string NoiDung { get; set; } = string.Empty;
            public string? LienKet { get; set; }
        }

        [Authorize]
        [HttpPost("admin/send")]
        public async Task<IActionResult> SendNotification([FromBody] NotificationDto dto)
        {
            if (!await IsAdminUserAsync()) return Forbid();
            if (string.IsNullOrWhiteSpace(dto.TieuDe) || string.IsNullOrWhiteSpace(dto.NoiDung))
                return BadRequest(new { Message = "Tiêu đề và nội dung không được để trống." });

            try
            {
                var notifs = new List<Notification>();
                if (dto.UserId.HasValue && dto.UserId.Value > 0)
                {
                    var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId.Value);
                    if (!userExists) return NotFound(new { Message = "Không tìm thấy User." });

                    notifs.Add(new Notification
                    {
                        UserId = dto.UserId.Value,
                        TieuDe = dto.TieuDe.Trim(),
                        NoiDung = dto.NoiDung.Trim(),
                        LienKet = dto.LienKet?.Trim(),
                        DaDoc = false,
                        TaoLuc = DateTime.Now
                    });
                }
                else
                {
                    var userIds = await _context.Users.Select(u => u.Id).ToListAsync();
                    foreach (var uid in userIds)
                    {
                        notifs.Add(new Notification
                        {
                            UserId = uid,
                            TieuDe = dto.TieuDe.Trim(),
                            NoiDung = dto.NoiDung.Trim(),
                            LienKet = dto.LienKet?.Trim(),
                            DaDoc = false,
                            TaoLuc = DateTime.Now
                        });
                    }
                }

                if (notifs.Any())
                {
                    _context.Notifications.AddRange(notifs);
                    await _context.SaveChangesAsync();
                }

                return Ok(new { Message = $"Đã gửi thành công {notifs.Count} thông báo." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi gửi thông báo", Error = ex.Message });
            }
        }

        [Authorize]
        [HttpDelete("admin/{id}")]
        public async Task<IActionResult> DeleteNotificationAdmin(int id)
        {
            if (!await IsAdminUserAsync()) return Forbid();
            var notif = await _context.Notifications.FindAsync(id);
            if (notif == null) return NotFound(new { Message = "Không tìm thấy thông báo." });
            _context.Notifications.Remove(notif);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Xóa thông báo thành công." });
        }

        [Authorize]
        [HttpPost("admin/bulk-delete")]
        public async Task<IActionResult> BulkDeleteNotifications([FromBody] List<int> ids)
        {
            if (!await IsAdminUserAsync()) return Forbid();
            if (ids == null || ids.Count == 0) return BadRequest(new { Message = "Không có ID nào để xóa." });
            var notifs = await _context.Notifications.Where(n => ids.Contains(n.Id)).ToListAsync();
            if (notifs.Count == 0) return Ok(new { Message = "Không tìm thấy thông báo nào." });
            _context.Notifications.RemoveRange(notifs);
            await _context.SaveChangesAsync();
            return Ok(new { Message = $"Đã xóa {notifs.Count} thông báo." });
        }

        // --- Mark Read Methods ---

        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkRead(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();
            var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId.Value);
            if (notification == null) return NotFound();
            notification.DaDoc = true;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã đánh dấu đã đọc" });
        }

        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllRead()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();
            await _context.Notifications.Where(n => n.UserId == userId.Value && !n.DaDoc).ExecuteUpdateAsync(s => s.SetProperty(n => n.DaDoc, true));
            return Ok(new { message = "Đã đánh dấu tất cả đã đọc" });
        }
    }
}
