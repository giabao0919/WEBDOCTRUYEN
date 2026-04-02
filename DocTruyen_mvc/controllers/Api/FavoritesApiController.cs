using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DocTruyen.Controllers.Api
{
    [Route("api/favorites")]
    [ApiController]
    [Authorize]
    public class FavoritesApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FavoritesApiController(AppDbContext context)
        {
            _context = context;
        }

        // Helper method to get current user ID
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) && userId > 0 ? userId : 0;
        }

        [HttpGet]
        public async Task<IActionResult> GetFavorites()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId <= 0) return Unauthorized();

                var favorites = await _context.Favorites
                    .Where(f => f.UserId == userId)
                    .Include(f => f.Truyen)
                    .OrderByDescending(f => f.ThemLuc)
                    .Select(f => new {
                        f.Id,
                        f.UserId,
                        f.TruyenId,
                        ThemLuc = f.ThemLuc,
                        truyen = f.Truyen == null ? null : new { 
                            f.Truyen.Id, 
                            f.Truyen.Ten, 
                            f.Truyen.Anh,
                            Trang_thai = f.Truyen.TrangThai,
                            LuotXem = f.Truyen.LuotXem,
                            TacGia = f.Truyen.TacGia != null ? new { f.Truyen.TacGia.Id, f.Truyen.TacGia.Ten } : null,
                            TruyenLoais = f.Truyen.TruyenLoais.Select(tl => new {
                                tl.LoaiId,
                                Loai = tl.Loai != null ? new { tl.Loai.Id, tl.Loai.Ten } : null
                            })
                        }
                    })
                    .AsNoTracking()
                    .ToListAsync();

                return Ok(favorites);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ GetFavorites error: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi server khi tải danh sách theo dõi", error = ex.Message });
            }
        }

        // POST /api/favorites
        [HttpPost]
        public async Task<IActionResult> AddToFavorites([FromBody] FavoriteDto dto)
        {
            try
            {
                if (dto == null || dto.TruyenId <= 0)
                    return BadRequest(new { message = "TruyenId không hợp lệ" });

                var userId = GetCurrentUserId();
                if (userId == 0) return Unauthorized();

                // Kiểm tra truyện có tồn tại không
                var truyen = await _context.Truyen.FindAsync(dto.TruyenId);
                if (truyen == null)
                    return NotFound(new { message = "Truyện không tồn tại" });

                // Kiểm tra đã theo dõi chưa
                var existing = await _context.Favorites
                    .FirstOrDefaultAsync(f => f.UserId == userId && f.TruyenId == dto.TruyenId);

                if (existing != null)
                    return BadRequest(new { message = "Đã theo dõi truyện này" });

                var favorite = new Favorite
                {
                    UserId = userId,
                    TruyenId = dto.TruyenId,
                    ThemLuc = DateTime.UtcNow
                };

                _context.Favorites.Add(favorite);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Đã thêm vào danh sách theo dõi", success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ AddToFavorites error: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi server khi thêm truyện", error = ex.Message });
            }
        }

        // DELETE /api/favorites/{truyenId}
        [HttpDelete("{truyenId}")]
        public async Task<IActionResult> RemoveFromFavorites(int truyenId)
        {
            try
            {
                if (truyenId <= 0)
                    return BadRequest(new { message = "TruyenId không hợp lệ" });

                var userId = GetCurrentUserId();
                if (userId == 0) return Unauthorized();

                var favorite = await _context.Favorites
                    .FirstOrDefaultAsync(f => f.UserId == userId && f.TruyenId == truyenId);

                if (favorite == null)
                    return NotFound(new { message = "Không tìm thấy trong danh sách theo dõi" });

                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Đã xóa khỏi danh sách theo dõi", success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ RemoveFromFavorites error: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi server khi xóa truyện", error = ex.Message });
            }
        }

        // GET /api/favorites/check/{truyenId}
        [HttpGet("check/{truyenId}")]
        public async Task<IActionResult> CheckFavorite(int truyenId)
        {
            try
            {
                if (truyenId <= 0)
                    return BadRequest(new { message = "TruyenId không hợp lệ" });

                var userId = GetCurrentUserId();
                if (userId == 0) return Unauthorized();

                var isFavorite = await _context.Favorites
                    .AnyAsync(f => f.UserId == userId && f.TruyenId == truyenId);

                return Ok(new { isFavorite = isFavorite, success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ CheckFavorite error: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi server", error = ex.Message });
            }
        }

        public class FavoriteDto
        {
            public int TruyenId { get; set; }
        }
    }
}