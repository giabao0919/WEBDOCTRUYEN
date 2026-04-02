using DocTruyen.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DocTruyen.Controllers.Api
{
    /// <summary>
    /// Admin-only endpoints for managing Comments and Ratings
    /// </summary>
    [Route("api/admin")]
    [ApiController]
    public class AdminDataApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminDataApiController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            if (string.IsNullOrEmpty(token) && Request.Cookies.TryGetValue("authToken", out var cookieToken))
                token = cookieToken;
            if (string.IsNullOrEmpty(token)) return false;
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                var levelClaim = jwt.Claims.FirstOrDefault(c => c.Type == "Level");
                if (levelClaim != null && int.TryParse(levelClaim.Value, out var level)) return level >= 2;
            }
            catch { }
            // fallback: check username
            try
            {
                var token2 = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                if (string.IsNullOrEmpty(token2) && Request.Cookies.TryGetValue("authToken", out var ct)) token2 = ct;
                if (!string.IsNullOrEmpty(token2))
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jwt = handler.ReadJwtToken(token2);
                    var nameClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name || c.Type == "name" || c.Type == "unique_name");
                    if (nameClaim?.Value == "admin") return true;
                }
            }
            catch { }
            return false;
        }

        // ==================== COMMENTS ====================

        // GET /api/admin/comments
        [HttpGet("comments")]
        public async Task<IActionResult> GetAllComments()
        {
            if (!IsAdmin()) return Unauthorized();

            var comments = await _context.Comments
                .AsNoTracking()
                .Include(c => c.User)
                .Include(c => c.Truyen)
                .OrderByDescending(c => c.TaoLuc)
                .Select(c => new
                {
                    c.Id,
                    Content = c.NoiDung,
                    TaoLuc = c.TaoLuc,
                    c.UserId,
                    c.TruyenId,
                    c.ChapId,
                    ParentCommentId = c.BinhLuanChaId,
                    userName = c.User != null ? c.User.TaiKhoan : "Ẩn danh",
                    truyenTen = c.Truyen != null ? c.Truyen.Ten : null
                })
                .ToListAsync();

            return Ok(comments);
        }

        // ==================== RATINGS ====================

        // GET /api/admin/ratings
        [HttpGet("ratings")]
        public async Task<IActionResult> GetAllRatings()
        {
            if (!IsAdmin()) return Unauthorized();

            var ratings = await _context.Ratings
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Truyen)
                .OrderByDescending(r => r.TaoLuc)
                .Select(r => new
                {
                    r.Id,
                    Star = r.SaoSo,
                    ReviewText = r.NhanXet,
                    TaoLuc = r.TaoLuc,
                    r.UserId,
                    r.TruyenId,
                    userName = r.User != null ? r.User.TaiKhoan : null,
                    truyenTen = r.Truyen != null ? r.Truyen.Ten : null
                })
                .ToListAsync();

            return Ok(ratings);
        }

        // DELETE /api/admin/ratings/{id}
        [HttpDelete("ratings/{id}")]
        public async Task<IActionResult> DeleteRating(int id)
        {
            if (!IsAdmin()) return Unauthorized();

            var rating = await _context.Ratings.FindAsync(id);
            if (rating == null) return NotFound();

            _context.Ratings.Remove(rating);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa đánh giá" });
        }
    }
}
