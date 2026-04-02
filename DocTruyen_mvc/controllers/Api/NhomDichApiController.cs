using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DocTruyen.Controllers.Api
{
    [Route("api/nhomdich")]
    [ApiController]
    public class NhomDichApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NhomDichApiController(AppDbContext context)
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
            return false;
        }

        // GET /api/nhomdich
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try {
                var nhoms = await _context.NhomDich
                    .AsNoTracking()
                    .Select(n => new
                    {
                        n.Id,
                        n.TenNhom,
                        n.Mota,
                        n.TruongNhomId,
                        soTruyen = n.Truyens.Count()
                    })
                    .OrderBy(n => n.TenNhom)
                    .ToListAsync();

                return Ok(nhoms);
            } catch (Exception ex) {
                return StatusCode(500, new { 
                    Message = "Lỗi truy vấn dữ liệu Nhóm dịch", 
                    Error = ex.Message,
                    Details = ex.InnerException?.Message 
                });
            }
        }

        // GET /api/nhomdich/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var nhom = await _context.NhomDich.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id);
            if (nhom == null) return NotFound();
            return Ok(nhom);
        }

        // POST /api/nhomdich
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] NhomDichDto dto)
        {
            if (!IsAdmin()) return Unauthorized(new { message = "Cần quyền admin" });
            if (string.IsNullOrWhiteSpace(dto.TenNhom))
                return BadRequest(new { message = "Tên nhóm không được để trống" });

            var nhom = new NhomDich
            {
                TenNhom = dto.TenNhom.Trim(),
                Mota = dto.Mota?.Trim()
            };

            _context.NhomDich.Add(nhom);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã thêm nhóm dịch", id = nhom.Id });
        }

        // PUT /api/nhomdich/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] NhomDichDto dto)
        {
            if (!IsAdmin()) return Unauthorized(new { message = "Cần quyền admin" });

            var nhom = await _context.NhomDich.FindAsync(id);
            if (nhom == null) return NotFound();

            nhom.TenNhom = dto.TenNhom?.Trim() ?? nhom.TenNhom;
            nhom.Mota = dto.Mota?.Trim();

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã cập nhật nhóm dịch" });
        }

        // DELETE /api/nhomdich/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return Unauthorized(new { message = "Cần quyền admin" });

            var nhom = await _context.NhomDich.FindAsync(id);
            if (nhom == null) return NotFound();

            // Detach truyens from this group
            await _context.Truyen
                .Where(t => t.NhomDichId == id)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.NhomDichId, (int?)null));

            _context.NhomDich.Remove(nhom);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa nhóm dịch" });
        }
    }

    public class NhomDichDto
    {
        public string TenNhom { get; set; } = string.Empty;
        public string? Mota { get; set; }
    }
}
