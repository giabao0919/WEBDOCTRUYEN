using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DocTruyen.Controllers.Api
{
    [Route("api/truyen")]
    [ApiController]
    public class TruyenApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TruyenApiController(AppDbContext context)
        {
            _context = context;
        }

        // ---- DTOs ----
        private void LogRequestBody()
        {
            try {
                Request.EnableBuffering();
                Request.Body.Position = 0;
                using var reader = new StreamReader(Request.Body);
                var body = reader.ReadToEndAsync().Result;
                Request.Body.Position = 0; // Reset for the model binder
                Console.WriteLine($"📦 Full Request Body: {body}");
            } catch { /* ignore */ }
        }

        public class TruyenDto
        {
            [Required(ErrorMessage = "Tên truyện không được để trống")]
            [StringLength(200, ErrorMessage = "Tên truyện không được vượt quá 200 ký tự")]
            public string? Ten { get; set; }

            [Required(ErrorMessage = "ID tác giả không được để trống")]
            public int? TacGiaId { get; set; }

            public string? Anh { get; set; }

            [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự")]
            public string? MoTa { get; set; }

            public byte TrangThai { get; set; } = 0;
            public List<int>? LoaiIds { get; set; }
        }

        public class ChapDto
        {
            [Required(ErrorMessage = "Số chương không được để trống")]
            [Range(0.1, double.MaxValue, ErrorMessage = "Số chương phải lớn hơn 0")]
            public double SoChap { get; set; }

            [StringLength(200, ErrorMessage = "Tiêu đề chương không được vượt quá 200 ký tự")]
            public string? TieuDe { get; set; }

            [Required(ErrorMessage = "Nội dung chương không được để trống")]
            public string? NoiDung { get; set; }

            [Range(0, 1000000, ErrorMessage = "Giá tiền không hợp lệ")]
            public int GiaTien { get; set; } = 0;
        }

        // =========================================================
        // TRUYEN - READ
        // =========================================================

        // GET /api/truyen
        [HttpGet]
        public async Task<IActionResult> GetTruyens([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var truyensQuery = _context.Truyen
                .Include(t => t.TacGia)
                .OrderByDescending(t => t.Id);

            var totalItems = await truyensQuery.CountAsync();

            var truyens = await truyensQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.Id,
                    t.Ten,
                    t.Anh,
                    TacGia = t.TacGia != null ? t.TacGia.Ten : "Đang cập nhật",
                    t.LuotXem,
                    TrangThai = t.TrangThai == 1 ? "Hoàn thành" : "Đang ra"
                })
                .ToListAsync();

            return Ok(new
            {
                TotalItems = totalItems,
                Page = page,
                PageSize = pageSize,
                Data = truyens
            });
        }

        // GET /api/truyen/search?q=...
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string q = "", [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(q))
                return BadRequest(new { Message = "Từ khóa tìm kiếm không được để trống." });

            var query = _context.Truyen
                .Include(t => t.TacGia)
                .Where(t => t.Ten!.Contains(q) || (t.MoTa != null && t.MoTa.Contains(q)))
                .OrderByDescending(t => t.LuotXem);

            var totalItems = await query.CountAsync();

            var results = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.Id,
                    t.Ten,
                    t.Anh,
                    TacGia = t.TacGia != null ? t.TacGia.Ten : "Đang cập nhật",
                    t.LuotXem,
                    TrangThai = t.TrangThai == 1 ? "Hoàn thành" : "Đang ra"
                })
                .ToListAsync();

            return Ok(new
            {
                TotalItems = totalItems,
                Page = page,
                PageSize = pageSize,
                Keyword = q,
                Data = results
            });
        }

        // GET /api/truyen/loai/{loaiId}
        [HttpGet("loai/{loaiId}")]
        public async Task<IActionResult> GetByLoai(int loaiId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var loaiExists = await _context.Loai.AnyAsync(l => l.Id == loaiId);
            if (!loaiExists)
                return NotFound(new { Message = "Không tìm thấy thể loại." });

            var query = _context.Truyen_Loai
                .Where(tl => tl.LoaiId == loaiId)
                .Include(tl => tl.Truyen)
                    .ThenInclude(t => t!.TacGia)
                .Select(tl => tl.Truyen!)
                .OrderByDescending(t => t.Id);

            var totalItems = await query.CountAsync();

            var truyens = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.Id,
                    t.Ten,
                    t.Anh,
                    TacGia = t.TacGia != null ? t.TacGia.Ten : "Đang cập nhật",
                    t.LuotXem,
                    TrangThai = t.TrangThai == 1 ? "Hoàn thành" : "Đang ra"
                })
                .ToListAsync();

            return Ok(new
            {
                TotalItems = totalItems,
                Page = page,
                PageSize = pageSize,
                LoaiId = loaiId,
                Data = truyens
            });
        }

        // GET /api/truyen/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTruyenDetail(int id)
        {
            var truyen = await _context.Truyen
                .Include(t => t.TacGia)
                .Include(t => t.TruyenLoais)
                    .ThenInclude(tl => tl.Loai)
                .Where(t => t.Id == id)
                .Select(t => new
                {
                    t.Id,
                    t.Ten,
                    t.MoTa,
                    t.Anh,
                    t.LuotXem,
                    TrangThai = t.TrangThai == 1 ? "Hoàn thành" : "Đang ra",
                    TacGia = t.TacGia != null ? t.TacGia.Ten : "Đang cập nhật",
                    TacGiaId = t.TacGiaId,
                    TheLoais = t.TruyenLoais != null 
                        ? t.TruyenLoais.Select(tl => new { Id = tl.Loai != null ? tl.Loai.Id : 0, Ten = tl.Loai != null ? tl.Loai.Ten : "N/A" }).Cast<object>().ToList() 
                        : new List<object>()
                })
                .FirstOrDefaultAsync();

            if (truyen == null)
                return NotFound(new { Message = "Không tìm thấy truyện." });

            return Ok(truyen);
        }

        // =========================================================
        // TRUYEN - CREATE / UPDATE / DELETE
        // =========================================================

        // POST /api/truyen
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateTruyen([FromBody] TruyenDto dto)
        {
            try
            {
                // Validate input
                if (dto == null)
                    return BadRequest(new { Message = "Dữ liệu không được để trống." });

                if (string.IsNullOrWhiteSpace(dto.Ten))
                    return BadRequest(new { Message = "Tên truyện không được để trống." });

                if (dto.Ten.Length > 200)
                    return BadRequest(new { Message = "Tên truyện không được vượt quá 200 ký tự." });

                // Validate TacGia exists if provided
                if (dto.TacGiaId.HasValue && dto.TacGiaId.Value > 0)
                {
                    var tacGiaExists = await _context.TacGia.AnyAsync(t => t.Id == dto.TacGiaId.Value);
                    if (!tacGiaExists)
                        return BadRequest(new { Message = "Tác giả không tồn tại." });
                }

                // Validate Loai IDs if provided
                if (dto.LoaiIds != null && dto.LoaiIds.Count > 0)
                {
                    var invalidLoaiIds = new List<int>();
                    foreach (var loaiId in dto.LoaiIds)
                    {
                        var loaiExists = await _context.Loai.AnyAsync(l => l.Id == loaiId);
                        if (!loaiExists) invalidLoaiIds.Add(loaiId);
                    }
                    if (invalidLoaiIds.Count > 0)
                        return BadRequest(new { Message = $"Các thể loại không hợp lệ: {string.Join(", ", invalidLoaiIds)}" });
                }

                // Create truyen
                var truyen = new Truyen
                {
                    Ten = dto.Ten.Trim(),
                    TacGiaId = dto.TacGiaId,
                    Anh = dto.Anh?.Trim(),
                    MoTa = dto.MoTa?.Trim(),
                    TrangThai = dto.TrangThai,
                    LuotXem = 0
                };

                _context.Truyen.Add(truyen);
                await _context.SaveChangesAsync();

                // Add categories if provided
                if (dto.LoaiIds != null && dto.LoaiIds.Count > 0)
                {
                    foreach (var loaiId in dto.LoaiIds)
                    {
                        _context.Truyen_Loai.Add(new TruyenLoai
                        {
                            TruyenId = truyen.Id,
                            LoaiId = loaiId
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                // Notify all users about new story
                var allUserIds = await _context.Users.Select(u => u.Id).ToListAsync();
                if (allUserIds.Any())
                {
                    var notifs = allUserIds.Select(uid => new Notification
                    {
                        UserId = uid,
                        TieuDe = "Truyện mới ra mắt! 🎉",
                        NoiDung = $"Truyện '{truyen.Ten}' vừa được đăng tải trên hệ thống. Khám phá ngay!",
                        LienKet = $"/Truyen/Detail/{truyen.Id}",
                        DaDoc = false,
                        TaoLuc = DateTime.Now
                    });
                    _context.Notifications.AddRange(notifs);
                    await _context.SaveChangesAsync();
                }

                return CreatedAtAction(nameof(GetTruyenDetail), new { id = truyen.Id }, new
                {
                    truyen.Id,
                    truyen.Ten,
                    truyen.Anh,
                    truyen.MoTa,
                    truyen.TrangThai
                });
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❁EDatabase error creating story: {dbEx.InnerException?.Message ?? dbEx.Message}");
                return StatusCode(500, new { Message = "Lỗi cơ sở dữ liệu khi thêm truyện", Error = dbEx.InnerException?.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❁ECreateTruyen error: {ex.Message}");
                return StatusCode(500, new { Message = "Lỗi server khi thêm truyện", Error = ex.Message });
            }
        }

        // PUT /api/truyen/{id}
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTruyen(int id, [FromBody] TruyenDto dto)
        {
            try
            {
                var truyen = await _context.Truyen.FindAsync(id);
                if (truyen == null)
                    return NotFound(new { Message = "Không tìm thấy truyện." });

                if (!string.IsNullOrWhiteSpace(dto.Ten))
                {
                    if (dto.Ten.Length > 200)
                        return BadRequest(new { Message = "Tên truyện không được vượt quá 200 ký tự." });
                    truyen.Ten = dto.Ten.Trim();
                }

                if (dto.TacGiaId.HasValue && dto.TacGiaId.Value > 0)
                {
                    var tacGiaExists = await _context.TacGia.AnyAsync(t => t.Id == dto.TacGiaId.Value);
                    if (!tacGiaExists)
                        return BadRequest(new { Message = "Tác giả không tồn tại." });
                    truyen.TacGiaId = dto.TacGiaId;
                }

                if (dto.Anh != null)
                    truyen.Anh = dto.Anh.Trim();
                if (dto.MoTa != null)
                    truyen.MoTa = dto.MoTa.Trim();

                truyen.TrangThai = dto.TrangThai;

                // Update categories if provided
                if (dto.LoaiIds != null)
                {
                    var oldLoais = _context.Truyen_Loai.Where(tl => tl.TruyenId == id).ToList();
                    _context.Truyen_Loai.RemoveRange(oldLoais);

                    foreach (var loaiId in dto.LoaiIds)
                    {
                        var loaiExists = await _context.Loai.AnyAsync(l => l.Id == loaiId);
                        if (loaiExists)
                        {
                            _context.Truyen_Loai.Add(new TruyenLoai
                            {
                                TruyenId = id,
                                LoaiId = loaiId
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();
                return Ok(new { Message = "Cập nhật truyện thành công.", Id = id });
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❁EDatabase error updating story: {dbEx.InnerException?.Message ?? dbEx.Message}");
                return StatusCode(500, new { Message = "Lỗi cơ sở dữ liệu khi cập nhật truyện", Error = dbEx.InnerException?.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❁EUpdateTruyen error: {ex.Message}");
                return StatusCode(500, new { Message = "Lỗi server khi cập nhật truyện", Error = ex.Message });
            }
        }

        // DELETE /api/truyen/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTruyen(int id)
        {
            try
            {
                var truyen = await _context.Truyen.FindAsync(id);
                if (truyen == null)
                    return NotFound(new { Message = "Không tìm thấy truyện." });

                // Delete NoAction related entities first
                var history = _context.ReadingHistories.Where(h => h.TruyenId == id);
                _context.ReadingHistories.RemoveRange(history);

                var comments = _context.Comments.Where(c => c.TruyenId == id);
                _context.Comments.RemoveRange(comments);

                var ratings = _context.Ratings.Where(r => r.TruyenId == id);
                _context.Ratings.RemoveRange(ratings);

                var favorites = _context.Favorites.Where(f => f.TruyenId == id);
                _context.Favorites.RemoveRange(favorites);

                var truyenLoois = _context.Truyen_Loai.Where(tl => tl.TruyenId == id);
                _context.Truyen_Loai.RemoveRange(truyenLoois);

                // Handle Chaps & PurchasedChapters
                var chaps = _context.Chap.Where(c => c.TruyenId == id);
                var chapIds = chaps.Select(c => c.Id);
                var purchased = _context.PurchasedChapters.Where(p => chapIds.Contains(p.ChapId));
                _context.PurchasedChapters.RemoveRange(purchased);

                _context.Chap.RemoveRange(chaps);
                _context.Truyen.Remove(truyen);
                await _context.SaveChangesAsync();
                
                return Ok(new { Message = "Đã xóa truyện thành công." });
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❁EDatabase error deleting story: {dbEx.InnerException?.Message ?? dbEx.Message}");
                return StatusCode(500, new { Message = "Lỗi cơ sở dữ liệu khi xóa truyện", Error = dbEx.InnerException?.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❁EDeleteTruyen error: {ex.Message}");
                return StatusCode(500, new { Message = "Lỗi server khi xóa truyện", Error = ex.Message });
            }
        }

        // =========================================================
        // CHAP - READ
        // =========================================================

        // GET /api/truyen/{id}/chaps
        [HttpGet("{id}/chaps")]
        public async Task<IActionResult> GetChaps(int id)
        {
            var truyenExists = await _context.Truyen.AnyAsync(t => t.Id == id);
            if (!truyenExists)
                return NotFound(new { Message = "Không tìm thấy truyện." });

            var chaps = await _context.Chap
                .Where(c => c.TruyenId == id)
                .OrderBy(c => c.SoChap)
                .Select(c => new
                {
                    c.Id,
                    c.SoChap,
                    c.TieuDe,
                    c.NgayDang,
                    c.GiaTien
                })
                .ToListAsync();

            return Ok(chaps);
        }

        // GET /api/truyen/chaps/{chapId}
        [HttpGet("chaps/{chapId}")]
        public async Task<IActionResult> GetChapDetail(int chapId)
        {
            var chap = await _context.Chap.FirstOrDefaultAsync(c => c.Id == chapId);

            if (chap == null)
                return NotFound(new { Message = "Không tìm thấy chương." });

            bool isLocked = false;
            if (chap.GiaTien > 0)
            {
                bool isAdmin = await IsAdminUserAsync();
                bool hasPurchased = false;

                var uid = await GetUserIdAsync();
                if (uid.HasValue)
                {
                    hasPurchased = await _context.PurchasedChapters.AnyAsync(p => p.UserId == uid.Value && p.ChapId == chapId);
                }

                isLocked = !isAdmin && !hasPurchased;
            }

            return Ok(new
            {
                chap.Id,
                chap.TruyenId,
                chap.SoChap,
                chap.TieuDe,
                NoiDung = isLocked ? null : chap.NoiDung,
                chap.NgayDang,
                chap.GiaTien,
                IsLocked = isLocked
            });
        }

        // =========================================================
        // CHAP - CREATE / UPDATE / DELETE
        // =========================================================

        // POST /api/truyen/{id}/chaps
        [Authorize]
        [HttpPost("{id}/chaps")]
        public async Task<IActionResult> CreateChap(int id, [FromBody] ChapDto dto)
        {
            try
            {
                Console.WriteLine($"📝 Creating Chapter for Truyen {id}: So {dto.SoChap}, Title {dto.TieuDe}, GiaTien {dto.GiaTien}");
                LogRequestBody(); // Helper for extra debugging

                var truyenExists = await _context.Truyen.AnyAsync(t => t.Id == id);
                if (!truyenExists)
                    return NotFound(new { Message = "Không tìm thấy truyện." });

                // Validate input
                if (dto == null)
                    return BadRequest(new { Message = "Dữ liệu chương không được để trống." });

                if (dto.SoChap <= 0)
                    return BadRequest(new { Message = "Số chương phải lớn hơn 0." });

                if (string.IsNullOrWhiteSpace(dto.NoiDung))
                    return BadRequest(new { Message = "Nội dung chương không được để trống." });

                // Check duplicate chapter number
                var chapExists = await _context.Chap.AnyAsync(c => c.TruyenId == id && c.SoChap == dto.SoChap);
                if (chapExists)
                    return BadRequest(new { Message = $"Chương {dto.SoChap} đã tồn tại trong truyện này." });

                var chap = new Chap
                {
                    TruyenId = id,
                    SoChap = dto.SoChap,
                    TieuDe = dto.TieuDe?.Trim(),
                    NoiDung = dto.NoiDung.Trim(),
                    NgayDang = DateTime.Now,
                    GiaTien = dto.GiaTien
                };

                _context.Chap.Add(chap);
                await _context.SaveChangesAsync();

                // Notify followers about new chapter
                var followerIds = await _context.Favorites.Where(f => f.TruyenId == id).Select(f => f.UserId).ToListAsync();
                if (followerIds.Any())
                {
                    var truyenInfo = await _context.Truyen.FindAsync(id);
                    var truyenTen = truyenInfo?.Ten ?? "Một truyện bạn theo dõi";
                    var notifs = followerIds.Select(uid => new Notification
                    {
                        UserId = uid,
                        TieuDe = "Chương mới! 📖",
                        NoiDung = $"'{truyenTen}' vừa cập nhật chương {chap.SoChap}.",
                        LienKet = $"/Truyen/DocChuong/{chap.Id}",
                        DaDoc = false,
                        TaoLuc = DateTime.Now
                    });
                    _context.Notifications.AddRange(notifs);
                    await _context.SaveChangesAsync();
                }

                return CreatedAtAction(nameof(GetChapDetail), new { chapId = chap.Id }, new
                {
                    chap.Id,
                    chap.TruyenId,
                    chap.SoChap,
                    chap.TieuDe,
                    chap.NgayDang
                });
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❁EDatabase error creating chapter: {dbEx.InnerException?.Message ?? dbEx.Message}");
                return StatusCode(500, new { Message = "Lỗi cơ sở dữ liệu khi thêm chương", Error = dbEx.InnerException?.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❁ECreateChap error: {ex.Message}");
                return StatusCode(500, new { Message = "Lỗi server khi thêm chương", Error = ex.Message });
            }
        }

        // PUT /api/truyen/chaps/{chapId}
        [Authorize]
        [HttpPut("chaps/{chapId}")]
        public async Task<IActionResult> UpdateChap(int chapId, [FromBody] ChapDto dto)
        {
            try
            {
                Request.EnableBuffering();
                LogRequestBody();
                Console.WriteLine($"📝 Updating Chapter {chapId}: So {dto.SoChap}, Title {dto.TieuDe}, GiaTien {dto.GiaTien}");
                
                var chap = await _context.Chap.FindAsync(chapId);
                if (chap == null)
                    return NotFound(new { Message = "Không tìm thấy chương." });

                if (dto == null)
                    return BadRequest(new { Message = "Dữ liệu chương không được để trống." });

                if (dto.SoChap <= 0)
                    return BadRequest(new { Message = "Số chương phải lớn hơn 0." });

                if (string.IsNullOrWhiteSpace(dto.NoiDung))
                    return BadRequest(new { Message = "Nội dung chương không được để trống." });

                chap.SoChap = dto.SoChap;
                if (dto.TieuDe != null)
                    chap.TieuDe = dto.TieuDe.Trim();
                if (dto.NoiDung != null)
                    chap.NoiDung = dto.NoiDung.Trim();
                chap.GiaTien = dto.GiaTien;

                int rows = await _context.SaveChangesAsync();
                Console.WriteLine($"✁EUpdated Chapter {chapId}, affected {rows} rows");
                
                return Ok(new { Message = "Cập nhật chương thành công.", Id = chapId });
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❁EDatabase error updating chapter: {dbEx.InnerException?.Message ?? dbEx.Message}");
                return StatusCode(500, new { Message = "Lỗi cơ sở dữ liệu khi cập nhật chương", Error = dbEx.InnerException?.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❁EUpdateChap error: {ex.Message}");
                return StatusCode(500, new { Message = "Lỗi server khi cập nhật chương", Error = ex.Message });
            }
        }

        // DELETE /api/truyen/chaps/{chapId}
        [Authorize]
        [HttpDelete("chaps/{chapId}")]
        public async Task<IActionResult> DeleteChap(int chapId)
        {
            try
            {
                var chap = await _context.Chap.FindAsync(chapId);
                if (chap == null)
                    return NotFound(new { Message = "Không tìm thấy chương." });

                // Clear NoAction relations
                var history = _context.ReadingHistories.Where(h => h.ChapId == chapId);
                _context.ReadingHistories.RemoveRange(history);

                var purchased = _context.PurchasedChapters.Where(p => p.ChapId == chapId);
                _context.PurchasedChapters.RemoveRange(purchased);

                var comments = _context.Comments.Where(c => c.ChapId == chapId);
                _context.Comments.RemoveRange(comments);

                _context.Chap.Remove(chap);
                await _context.SaveChangesAsync();
                return Ok(new { Message = "Đã xóa chương thành công." });
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❁EDatabase error deleting chapter: {dbEx.InnerException?.Message ?? dbEx.Message}");
                return StatusCode(500, new { Message = "Lỗi cơ sở dữ liệu khi xóa chương", Error = dbEx.InnerException?.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❁EDeleteChap error: {ex.Message}");
                return StatusCode(500, new { Message = "Lỗi server khi xóa chương", Error = ex.Message });
            }
        }
        // DELETE /api/truyen/chaps/bulk-delete
        [Authorize]
        [HttpPost("chaps/bulk-delete")]
        public async Task<IActionResult> BulkDeleteChaps([FromBody] List<int> ids)
        {
            if (!await IsAdminUserAsync()) return Forbid();
            if (ids == null || ids.Count == 0) return BadRequest(new { Message = "Không có ID nào để xóa." });

            try
            {
                var chaps = await _context.Chap.Where(c => ids.Contains(c.Id)).ToListAsync();
                if (chaps.Count == 0) return Ok(new { Message = "Không tìm thấy chương nào để xóa." });

                var history = _context.ReadingHistories.Where(h => ids.Contains(h.ChapId));
                _context.ReadingHistories.RemoveRange(history);

                var purchased = _context.PurchasedChapters.Where(p => ids.Contains(p.ChapId));
                _context.PurchasedChapters.RemoveRange(purchased);

                var comments = _context.Comments.Where(c => ids.Contains(c.ChapId ?? 0));
                _context.Comments.RemoveRange(comments);

                _context.Chap.RemoveRange(chaps);
                await _context.SaveChangesAsync();

                return Ok(new { Message = $"Đã xóa thành công {chaps.Count} chương." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xóa hàng loạt chương.", Error = ex.Message });
            }
        }

        // DELETE /api/truyen/bulk-delete
        [Authorize]
        [HttpPost("bulk-delete")]
        public async Task<IActionResult> BulkDeleteTruyens([FromBody] List<int> ids)
        {
            if (!await IsAdminUserAsync()) return Forbid();
            if (ids == null || ids.Count == 0) return BadRequest(new { Message = "Không có ID nào để xóa." });

            try
            {
                var truyens = await _context.Truyen
                    .Include(t => t.Chaps)
                    .Include(t => t.TruyenLoais)
                    .Where(t => ids.Contains(t.Id))
                    .ToListAsync();

                if (truyens.Count == 0) return Ok(new { Message = "Không tìm thấy truyện nào để xóa." });

                var history = _context.ReadingHistories.Where(h => ids.Contains(h.TruyenId));
                _context.ReadingHistories.RemoveRange(history);

                var comments = _context.Comments.Where(c => ids.Contains(c.TruyenId));
                _context.Comments.RemoveRange(comments);

                var ratings = _context.Ratings.Where(r => ids.Contains(r.TruyenId));
                _context.Ratings.RemoveRange(ratings);

                var favorites = _context.Favorites.Where(f => ids.Contains(f.TruyenId));
                _context.Favorites.RemoveRange(favorites);

                var truyenLoais = _context.Truyen_Loai.Where(tl => ids.Contains(tl.TruyenId));
                _context.Truyen_Loai.RemoveRange(truyenLoais);

                var chaps = _context.Chap.Where(c => ids.Contains(c.TruyenId));
                var chapIds = chaps.Select(c => c.Id);
                var purchased = _context.PurchasedChapters.Where(p => chapIds.Contains(p.ChapId));
                _context.PurchasedChapters.RemoveRange(purchased);

                _context.Chap.RemoveRange(chaps);
                _context.Truyen.RemoveRange(truyens);
                await _context.SaveChangesAsync();

                return Ok(new { Message = $"Đã xóa thành công {truyens.Count} truyện." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi xóa hàng loạt truyện.", Error = ex.Message });
            }
        }

        // POST /api/truyen/{id}/chaps/bulk-GiaTien
        public class BulkPriceDto {
            public int GiaTien { get; set; }
            public double FromChapter { get; set; }
        }

        [Authorize]
        [HttpPost("{id}/chaps/bulk-GiaTien")]
        public async Task<IActionResult> BulkSetPrice(int id, [FromBody] BulkPriceDto dto)
        {
            if (!await IsAdminUserAsync()) return Forbid();
            if (dto.GiaTien < 0) return BadRequest(new { Message = "Giá tiền không hợp lệ" });

            try
            {
                var truyenExists = await _context.Truyen.AnyAsync(t => t.Id == id);
                if (!truyenExists) return NotFound(new { Message = "Không tìm thấy truyện." });

                var chapsToUpdate = await _context.Chap
                    .Where(c => c.TruyenId == id && c.SoChap >= dto.FromChapter)
                    .ToListAsync();
                    
                foreach(var c in chapsToUpdate) {
                    c.GiaTien = dto.GiaTien;
                }
                await _context.SaveChangesAsync();
                return Ok(new { Message = $"Đã cập nhật giá VIP cho {chapsToUpdate.Count} chương." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi cập nhật VIP.", Error = ex.Message });
            }
        }

        private async Task<bool> IsAdminUserAsync()
        {
            var user = HttpContext.User;
            if (user?.Identity == null || !user.Identity.IsAuthenticated)
            {
                var authResult = await HttpContext.AuthenticateAsync(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme);
                if (authResult.Succeeded && authResult.Principal != null)
                {
                    user = authResult.Principal;
                }
            }

            var userName = user?.Identity?.Name;
            if (userName == "admin") return true;
            var levelClaim = user?.FindFirst("Level")?.Value;
            return int.TryParse(levelClaim, out var level) && level >= 2;
        }

        private async Task<int?> GetUserIdAsync()
        {
            var user = HttpContext.User;
            if (user?.Identity == null || !user.Identity.IsAuthenticated)
            {
                var authResult = await HttpContext.AuthenticateAsync(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme);
                if (authResult.Succeeded && authResult.Principal != null)
                {
                    user = authResult.Principal;
                }
            }

            var idClaim = user?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                         ?? user?.FindFirst("id")?.Value
                         ?? user?.Claims.FirstOrDefault(c => c.Type == "id" || c.Type == "Id")?.Value;

            if (int.TryParse(idClaim, out var id)) return id;
            return null;
        }
    }
}
