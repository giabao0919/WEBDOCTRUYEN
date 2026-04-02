using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DocTruyen.Controllers.Api
{
    [Route("api/comments")]
    [ApiController]
    public class CommentsApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CommentsApiController(AppDbContext context)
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

        private string? GetCurrentUserName()
        {
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            if (string.IsNullOrEmpty(token) && Request.Cookies.TryGetValue("authToken", out var cookieToken))
                token = cookieToken;
            if (string.IsNullOrEmpty(token)) return null;
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                var nameClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name || c.Type == "unique_name" || c.Type == "name");
                return nameClaim?.Value;
            }
            catch { }
            return null;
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
            return false;
        }

        // GET /api/comments?truyenId=1&chapId=5
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int truyenId, [FromQuery] int? chapId)
        {
            try
            {
                var query = _context.Comments
                    .AsNoTracking()
                    .Include(c => c.User)
                    .Include(c => c.Replies).ThenInclude(r => r.User)
                    .Where(c => c.TruyenId == truyenId && c.BinhLuanChaId == null);

                if (chapId.HasValue)
                    query = query.Where(c => c.ChapId == chapId.Value);
                else
                    query = query.Where(c => c.ChapId == null);

                var comments = await query
                    .OrderByDescending(c => c.TaoLuc)
                    .Select(c => new
                    {
                        c.Id,
                        Content = c.NoiDung,
                        CreatedAt = c.TaoLuc,
                        ParentCommentId = c.BinhLuanChaId,
                        c.UserId,
                        userName = c.User != null ? c.User.TaiKhoan : "Ẩn danh",
                        replies = c.Replies.OrderBy(r => r.TaoLuc).Select(r => new
                        {
                            r.Id,
                            Content = r.NoiDung,
                            CreatedAt = r.TaoLuc,
                            r.UserId,
                            ParentCommentId = r.BinhLuanChaId,
                            userName = r.User != null ? r.User.TaiKhoan : "Ẩn danh"
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(comments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // POST /api/comments
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostCommentDto dto)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized(new { message = "Vui lòng đăng nhập để bình luận" });

            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest(new { message = "Nội dung bình luận không được để trống" });

            var comment = new Comment
            {
                UserId = userId.Value,
                TruyenId = dto.TruyenId,
                ChapId = dto.ChapId,
                NoiDung = dto.Content.Trim(),
                BinhLuanChaId = dto.ParentCommentId,
                TaoLuc = DateTime.Now
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            var userName = GetCurrentUserName();
            return Ok(new
            {
                comment.Id,
                Content = comment.NoiDung,
                TaoLuc = comment.TaoLuc,
                comment.UserId,
                ParentCommentId = comment.BinhLuanChaId,
                userName = userName ?? "Ẩn danh",
                replies = new List<object>()
            });
        }

        // DELETE /api/comments/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return NotFound();

            if (comment.UserId != userId && !IsAdmin())
                return Forbid();

            // Delete replies first
            var replies = _context.Comments.Where(c => c.BinhLuanChaId == id);
            _context.Comments.RemoveRange(replies);
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xóa bình luận" });
        }
    }

    public class PostCommentDto
    {
        public int TruyenId { get; set; }
        public int? ChapId { get; set; }
        public string Content { get; set; } = string.Empty;
        public int? ParentCommentId { get; set; }
    }
}
