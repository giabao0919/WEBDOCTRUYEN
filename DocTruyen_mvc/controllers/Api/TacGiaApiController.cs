using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocTruyen.Controllers.Api
{
    [Route("api/tacgia")]
    [ApiController]
    public class TacGiaApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TacGiaApiController(AppDbContext context)
        {
            _context = context;
        }

        // DTO
        public class TacGiaDto
        {
            public string? Ten { get; set; }
            public string? TieuSu { get; set; }
            public string? AnhDaiDien { get; set; }
        }

        // GET /api/tacgia
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? query = null, [FromQuery] string? sort = "az")
        {
            var tacGiaQuery = _context.TacGia.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                tacGiaQuery = tacGiaQuery.Where(tg => tg.Ten!.Contains(query));
            }

            // Sorting
            tacGiaQuery = sort switch
            {
                "za" => tacGiaQuery.OrderByDescending(tg => tg.Ten),
                "sotruyen_desc" => tacGiaQuery.OrderByDescending(tg => tg.Truyens!.Count),
                "sotruyen_asc" => tacGiaQuery.OrderBy(tg => tg.Truyens!.Count),
                _ => tacGiaQuery.OrderBy(tg => tg.Ten)
            };

            var list = await tacGiaQuery
                .Select(tg => new
                {
                    tg.Id,
                    tg.Ten,
                    tg.TieuSu,
                    tg.AnhDaiDien,
                    SoTruyen = tg.Truyens != null ? tg.Truyens.Count : 0
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("suggestions")]
        public async Task<IActionResult> GetSuggestions([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return Ok(new List<object>());

            var suggestions = await _context.TacGia
                .Where(tg => tg.Ten!.Contains(q))
                .OrderBy(tg => tg.Ten)
                .Take(5)
                .Select(tg => new { id = tg.Id, ten = tg.Ten })
                .ToListAsync();

            return Ok(suggestions);
        }

        // GET /api/tacgia/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tacGia = await _context.TacGia
                .Include(tg => tg.Truyens)
                .Where(tg => tg.Id == id)
                .Select(tg => new
                {
                    tg.Id,
                    tg.Ten,
                    tg.TieuSu,
                    tg.AnhDaiDien,
                    Truyens = tg.Truyens!.Select(t => new
                    {
                        t.Id,
                        t.Ten,
                        t.Anh,
                        t.LuotXem,
                        TrangThai = t.TrangThai == 1 ? "Hoàn thành" : "Đang ra"
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (tacGia == null)
                return NotFound(new { Message = "Không tìm thấy tác giả." });

            return Ok(tacGia);
        }

        // POST /api/tacgia
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TacGiaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Ten))
                return BadRequest(new { Message = "Tên tác giả không được để trống." });

            var tacGia = new TacGia
            {
                Ten = dto.Ten,
                TieuSu = dto.TieuSu,
                AnhDaiDien = dto.AnhDaiDien
            };

            _context.TacGia.Add(tacGia);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = tacGia.Id }, new
            {
                tacGia.Id,
                tacGia.Ten,
                tacGia.TieuSu,
                tacGia.AnhDaiDien
            });
        }

        // PUT /api/tacgia/{id}
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TacGiaDto dto)
        {
            var tacGia = await _context.TacGia.FindAsync(id);
            if (tacGia == null)
                return NotFound(new { Message = "Không tìm thấy tác giả." });

            if (!string.IsNullOrWhiteSpace(dto.Ten))
                tacGia.Ten = dto.Ten;
            if (dto.TieuSu != null)
                tacGia.TieuSu = dto.TieuSu;
            if (dto.AnhDaiDien != null)
                tacGia.AnhDaiDien = dto.AnhDaiDien;

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Cập nhật tác giả thành công.", Id = id });
        }

        // DELETE /api/tacgia/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tacGia = await _context.TacGia.FindAsync(id);
            if (tacGia == null)
                return NotFound(new { Message = "Không tìm thấy tác giả." });

            _context.TacGia.Remove(tacGia);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Đã xóa tác giả thành công." });
        }
        // DELETE /api/tacgia/bulk-delete
        [Authorize]
        [HttpPost("bulk-delete")]
        public async Task<IActionResult> BulkDeleteTacGia([FromBody] List<int> ids)
        {
            if (!IsAdminUser()) return Forbid();
            if (ids == null || ids.Count == 0) return BadRequest(new { Message = "Không có ID nào để xóa." });

            try
            {
                var authors = await _context.TacGia.Where(a => ids.Contains(a.Id)).ToListAsync();
                if (authors.Count == 0) return NotFound(new { Message = "Không tìm thấy tác giả tương ứng." });

                _context.TacGia.RemoveRange(authors);
                await _context.SaveChangesAsync();

                return Ok(new { Message = $"Đã xóa thành công {authors.Count} tác giả." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xóa hàng loạt tác giả.", Error = ex.Message });
            }
        }

        private bool IsAdminUser()
        {
            var userName = User.Identity?.Name;
            if (userName == "admin") return true;
            var levelClaim = User.FindFirst("Level")?.Value;
            return int.TryParse(levelClaim, out var level) && level >= 2;
        }
    }
}
