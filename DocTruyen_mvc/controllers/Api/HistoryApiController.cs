using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DocTruyen.Controllers.Api
{
    [Route("api/history")]
    [ApiController]
    [Authorize]
    public class HistoryApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HistoryApiController(AppDbContext context)
        {
            _context = context;
        }

        // Helper method to get current user ID
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) && userId > 0 ? userId : 0;
        }

        // GET /api/history
        [HttpGet]
        public async Task<IActionResult> GetHistory()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0) return Unauthorized();

                var history = await _context.ReadingHistories
                    .Where(h => h.UserId == userId)
                    .Include(h => h.Truyen)
                    .Include(h => h.Chap)
                    .OrderByDescending(h => h.DocLanCuoi)
                    .Select(h => new {
                        h.Id,
                        h.UserId,
                        h.TruyenId,
                        h.ChapId,
                        tieude = h.Truyen != null ? h.Truyen.Ten : null,
                        soChap = h.Chap != null ? (double?)h.Chap.SoChap : null,
                        // Backward compatibility for Home/Index and other scripts
                        truyen = h.Truyen != null ? new { ten = h.Truyen.Ten, anh = h.Truyen.Anh } : null,
                        chap = h.Chap != null ? new { so_chap = (double?)h.Chap.SoChap, tieude = h.Chap.TieuDe } : null,
                        lastReadAt = h.DocLanCuoi,
                        truyenFull = h.Truyen == null ? null : new { h.Truyen.Id, h.Truyen.Ten, h.Truyen.Anh },
                        chapFull = h.Chap == null ? null : new { h.Chap.Id, tieude = h.Chap.TieuDe, soChap = (double?)h.Chap.SoChap }
                    })
                    .Take(50)
                    .ToListAsync();

                return Ok(history);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ GetHistory error: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi server khi tải lịch sự̉ đọc", error = ex.Message });
            }
        }

        // POST /api/history
        [HttpPost]
        public async Task<IActionResult> AddToHistory([FromBody] HistoryDto dto)
        {
            try
            {
                if (dto == null || dto.TruyenId <= 0 || dto.ChapId <= 0)
                    return BadRequest(new { message = "TruyenId hoăc ChapId không hợp lệ" });

                var userId = GetCurrentUserId();
                if (userId == 0) return Unauthorized();

                // Kiểm tra cương vă chương có tồn tại
                var chap = await _context.Chap.FindAsync(dto.ChapId);
                if (chap == null || chap.TruyenId != dto.TruyenId)
                    return NotFound(new { message = "Chương không tồn tại" });

                var history = await _context.ReadingHistories
                    .FirstOrDefaultAsync(h => h.UserId == userId && h.TruyenId == dto.TruyenId);

                if (history == null)
                {
                    history = new ReadingHistory
                    {
                        UserId = userId,
                        TruyenId = dto.TruyenId,
                        ChapId = dto.ChapId,
                        DocLanCuoi = DateTime.UtcNow
                    };
                    _context.ReadingHistories.Add(history);
                }
                else
                {
                    history.ChapId = dto.ChapId;
                    history.DocLanCuoi = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                return Ok(new { message = "Đã cậ p nhật lịch sự̉", success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ AddToHistory error: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi server", error = ex.Message });
            }
        }

        // DELETE /api/history/{truyenId}
        [HttpDelete("{truyenId}")]
        public async Task<IActionResult> RemoveFromHistory(int truyenId)
        {
            try
            {
                if (truyenId <= 0)
                    return BadRequest(new { message = "TruyenId không hợp lệ" });

                var userId = GetCurrentUserId();
                if (userId == 0) return Unauthorized();

                var history = await _context.ReadingHistories
                    .FirstOrDefaultAsync(h => h.UserId == userId && h.TruyenId == truyenId);

                if (history != null)
                {
                    _context.ReadingHistories.Remove(history);
                    await _context.SaveChangesAsync();
                }

                return Ok(new { message = "Đã xóa khỏi lịch sự̉ đọc", success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ RemoveFromHistory error: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi server", error = ex.Message });
            }
        }

        // DELETE /api/history (clear all)
        [HttpDelete]
        public async Task<IActionResult> ClearAllHistory()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0) return Unauthorized();

                var allHistory = await _context.ReadingHistories
                    .Where(h => h.UserId == userId)
                    .ToListAsync();

                if (allHistory.Count > 0)
                {
                    _context.ReadingHistories.RemoveRange(allHistory);
                    await _context.SaveChangesAsync();
                }

                return Ok(new { message = "Đã xóa toàn bộ lịch sự̉ đọc", success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ClearAllHistory error: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi server", error = ex.Message });
            }
        }

        // POST /api/history/touch/{truyenId}
        [HttpPost("touch/{truyenId}")]
        public async Task<IActionResult> TouchHistory(int truyenId)
        {
            try
            {
                if (truyenId <= 0) return BadRequest();

                var userId = GetCurrentUserId();
                if (userId == 0) return Unauthorized();

                var history = await _context.ReadingHistories
                    .FirstOrDefaultAsync(h => h.UserId == userId && h.TruyenId == truyenId);

                if (history != null)
                {
                    history.DocLanCuoi = DateTime.UtcNow;
                }
                else
                {
                    // Lấy chương đầu tiên của truyện
                    var firstChap = await _context.Chap
                        .Where(c => c.TruyenId == truyenId)
                        .OrderBy(c => c.SoChap)
                        .FirstOrDefaultAsync();

                    if (firstChap != null)
                    {
                        history = new ReadingHistory
                        {
                            UserId = userId,
                            TruyenId = truyenId,
                            ChapId = firstChap.Id,
                            DocLanCuoi = DateTime.UtcNow
                        };
                        _context.ReadingHistories.Add(history);
                    }
                }

                await _context.SaveChangesAsync();
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ TouchHistory error: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi server", error = ex.Message });
            }
        }

        public class HistoryDto
        {
            public int TruyenId { get; set; }
            public int ChapId { get; set; }
        }
    }
}