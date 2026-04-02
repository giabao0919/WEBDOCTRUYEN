using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DocTruyen.Controllers.Api
{
    [Route("api/users")]
    [ApiController]
    [Authorize]
    public class UsersApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersApiController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsAdminUser()
        {
            // Check if the current user is "admin" or has Level >= 2
            var userName = User.Identity?.Name;
            if (userName == "admin") return true;

            var levelClaim = User.FindFirst("Level")?.Value;
            return int.TryParse(levelClaim, out var level) && level >= 2;
        }

        // GET /api/users
        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] string? query = null, [FromQuery] string? sort = "acc_az")
        {
            if (!IsAdminUser())
            {
                return Forbid();
            }

            var userQuery = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                userQuery = userQuery.Where(u => u.TaiKhoan!.Contains(query));
            }

            // Sorting
            userQuery = sort switch
            {
                "acc_za" => userQuery.OrderByDescending(u => u.TaiKhoan),
                "level_desc" => userQuery.OrderByDescending(u => u.CapDo),
                "level_asc" => userQuery.OrderBy(u => u.CapDo),
                _ => userQuery.OrderBy(u => u.TaiKhoan)
            };

            var users = await userQuery
                .Select(u => new
                {
                    u.Id,
                    Acc = u.TaiKhoan,
                    Level = u.CapDo
                })
                .ToListAsync();

            return Ok(users);
        }

        // PUT /api/users/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateDto dto)
        {
            if (!IsAdminUser())
            {
                return Forbid();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { Message = "Không tìm thấy người dùng." });
            }

            // Update Level
            user.CapDo = dto.Level;
            
            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Cập nhật quyền hạn thành công." });
        }

        // DELETE /api/users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!IsAdminUser())
            {
                return Forbid();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { Message = "Không tìm thấy người dùng." });
            }

            // Prevent deleting the main admin account
            if (user.TaiKhoan == "admin")
            {
                return BadRequest(new { Message = "Không thể xóa tài khoản quản trị hệ thống." });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã xóa người dùng thành công." });
        }

        public class UserUpdateDto
        {
            public int Level { get; set; }
        }
        // DELETE /api/users/bulk-delete
        [Authorize]
        [HttpPost("bulk-delete")]
        public async Task<IActionResult> BulkDeleteUsers([FromBody] List<int> ids)
        {
            if (!IsAdminUser()) return Forbid();
            if (ids == null || ids.Count == 0) return BadRequest(new { Message = "Không có ID nào để xóa." });

            try
            {
                // Prevent self-deletion
                var currentUserId = 0;
                var idClaim = User.FindFirst("Id")?.Value;
                int.TryParse(idClaim, out currentUserId);

                var users = await _context.Users.Where(u => ids.Contains(u.Id) && u.Id != currentUserId).ToListAsync();
                if (users.Count == 0) return NotFound(new { Message = "Không tìm thấy người dùng tương ứng (hoặc bạn đang cố tự xóa chính mình)." });

                // Delete related data
                var userIds = users.Select(u => u.Id).ToList();
                var favorites = await _context.Favorites.Where(f => userIds.Contains(f.UserId)).ToListAsync();
                _context.Favorites.RemoveRange(favorites);

                var history = await _context.ReadingHistories.Where(h => userIds.Contains(h.UserId)).ToListAsync();
                _context.ReadingHistories.RemoveRange(history);

                _context.Users.RemoveRange(users);
                await _context.SaveChangesAsync();

                return Ok(new { Message = $"Đã xóa thành công {users.Count} người dùng." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xóa hàng loạt người dùng.", Error = ex.Message });
            }
        }
    }
}
