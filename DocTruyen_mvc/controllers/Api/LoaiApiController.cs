using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocTruyen.Controllers.Api
{
    [Route("api/loai")]
    [ApiController]
    public class LoaiApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LoaiApiController(AppDbContext context)
        {
            _context = context;
        }

        // DTO
        public class LoaiDto
        {
            public string? Ten { get; set; }
        }

        // GET /api/loai
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? query = null, [FromQuery] string? sort = "az")
        {
            var loaiQuery = _context.Loai.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                loaiQuery = loaiQuery.Where(l => l.Ten!.Contains(query));
            }

            // Sorting
            loaiQuery = sort switch
            {
                "za" => loaiQuery.OrderByDescending(l => l.Ten),
                "sotruyen_desc" => loaiQuery.OrderByDescending(l => l.TruyenLoais!.Count),
                _ => loaiQuery.OrderBy(l => l.Ten)
            };

            var list = await loaiQuery
                .Select(l => new
                {
                    l.Id,
                    l.Ten,
                    SoTruyen = l.TruyenLoais != null ? l.TruyenLoais.Count : 0
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET /api/loai/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var loai = await _context.Loai
                .Include(l => l.TruyenLoais!)
                    .ThenInclude(tl => tl.Truyen)
                .Where(l => l.Id == id)
                .Select(l => new
                {
                    l.Id,
                    l.Ten,
                    Truyens = l.TruyenLoais!.Select(tl => new
                    {
                        tl.Truyen!.Id,
                        tl.Truyen.Ten,
                        tl.Truyen.Anh,
                        View_count = tl.Truyen.LuotXem,
                        Trang_thai = tl.Truyen.TrangThai == 1 ? "Hoàn thành" : "Đang ra"
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (loai == null)
                return NotFound(new { Message = "Không tìm thấy thể loại." });

            return Ok(loai);
        }

        // POST /api/loai
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LoaiDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Ten))
                return BadRequest(new { Message = "Tên thể loại không được để trống." });

            // Check duplicate
            var exists = await _context.Loai.AnyAsync(l => l.Ten == dto.Ten);
            if (exists)
                return BadRequest(new { Message = "Thể loại đã tồn tại." });

            var loai = new Loai { Ten = dto.Ten };
            _context.Loai.Add(loai);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = loai.Id }, new
            {
                loai.Id,
                loai.Ten
            });
        }

        // PUT /api/loai/{id}
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LoaiDto dto)
        {
            var loai = await _context.Loai.FindAsync(id);
            if (loai == null)
                return NotFound(new { Message = "Không tìm thấy thể loại." });

            if (string.IsNullOrWhiteSpace(dto.Ten))
                return BadRequest(new { Message = "Tên thể loại không được để trống." });

            loai.Ten = dto.Ten;
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Cập nhật thể loại thành công.", Id = id });
        }

        // DELETE /api/loai/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var loai = await _context.Loai.FindAsync(id);
            if (loai == null)
                return NotFound(new { Message = "Không tìm thấy thể loại." });

            _context.Loai.Remove(loai);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Đã xóa thể loại thành công." });
        }
        // DELETE /api/loai/bulk-delete
        [Authorize]
        [HttpPost("bulk-delete")]
        public async Task<IActionResult> BulkDeleteLoai([FromBody] List<int> ids)
        {
            if (!IsAdminUser()) return Forbid();
            if (ids == null || ids.Count == 0) return BadRequest(new { Message = "Không có ID nào để xóa." });

            try
            {
                var loais = await _context.Loai.Where(l => ids.Contains(l.Id)).ToListAsync();
                if (loais.Count == 0) return NotFound(new { Message = "Không tìm thấy thể loại tương ứng." });

                // Remove related TruyenLoai records first
                var truyenLoais = await _context.Truyen_Loai.Where(tl => ids.Contains(tl.LoaiId)).ToListAsync();
                _context.Truyen_Loai.RemoveRange(truyenLoais);

                _context.Loai.RemoveRange(loais);
                await _context.SaveChangesAsync();

                return Ok(new { Message = $"Đã xóa thành công {loais.Count} thể loại." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xóa hàng loạt thể loại.", Error = ex.Message });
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
