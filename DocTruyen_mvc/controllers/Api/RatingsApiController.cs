using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DocTruyen.Controllers.Api
{
    [Route("api/ratings")]
    [ApiController]
    public class RatingsApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RatingsApiController(AppDbContext context)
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

        // GET /api/ratings/{truyenId}
        [HttpGet("{truyenId}")]
        public async Task<IActionResult> Get(int truyenId)
        {
            var ratings = await _context.Ratings
                .AsNoTracking()
                .Where(r => r.TruyenId == truyenId)
                .ToListAsync();

            var avg = ratings.Count > 0 ? ratings.Average(r => r.SaoSo) : 0;
            return Ok(new
            {
                truyenId,
                average = Math.Round(avg, 1),
                count = ratings.Count
            });
        }

        // GET /api/ratings/my/{truyenId}
        [HttpGet("my/{truyenId}")]
        public async Task<IActionResult> GetMy(int truyenId)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Ok(new { star = 0, reviewText = (string?)null });

            var rating = await _context.Ratings
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.TruyenId == truyenId && r.UserId == userId.Value);

            return Ok(new
            {
                star = rating?.SaoSo ?? 0,
                reviewText = rating?.NhanXet
            });
        }

        // POST /api/ratings
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostRatingDto dto)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized(new { message = "Vui lòng đăng nhập để đánh giá" });

            if (dto.Star < 1 || dto.Star > 5)
                return BadRequest(new { message = "Số sao phải từ 1 đến 5" });

            var existing = await _context.Ratings
                .FirstOrDefaultAsync(r => r.TruyenId == dto.TruyenId && r.UserId == userId.Value);

            if (existing != null)
            {
                existing.SaoSo = dto.Star;
                existing.NhanXet = dto.ReviewText;
                existing.TaoLuc = DateTime.Now;
            }
            else
            {
                _context.Ratings.Add(new Rating
                {
                    UserId = userId.Value,
                    TruyenId = dto.TruyenId,
                    SaoSo = dto.Star,
                    NhanXet = dto.ReviewText,
                    TaoLuc = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();

            // Return updated average
            var ratings = await _context.Ratings.AsNoTracking()
                .Where(r => r.TruyenId == dto.TruyenId).ToListAsync();
            var avg = ratings.Average(r => r.SaoSo);

            return Ok(new
            {
                message = "Đánh giá thành công",
                average = Math.Round(avg, 1),
                count = ratings.Count
            });
        }
    }

    public class PostRatingDto
    {
        public int TruyenId { get; set; }
        public int Star { get; set; }
        public string? ReviewText { get; set; }
    }
}
