using DocTruyen.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocTruyen.Controllers
{
    public class TruyenController : BaseController
    {
        public TruyenController(AppDbContext context) : base(context)
        {
        }

        // GET /Truyen/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                await LoadCommonData();

                var truyen = await _context.Truyen
                    .AsNoTracking()
                    .Include(t => t.TacGia)
                    .Include(t => t.Chaps)
                    .Include(t => t.TruyenLoais)
                    .ThenInclude(tl => tl.Loai)
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (truyen == null)
                    return NotFound();

                // Đã sử dụng UPDATE trực tiếp để tăng view count (làm cho cache vỏ lᫍc dữ liệu)
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE Truyen SET LuotXem = LuotXem + 1 WHERE Id = {id}");

                // Lấy top 5 truyện theo view count
                var topMonthly = await _context.Truyen
                    .AsNoTracking()
                    .OrderByDescending(t => t.LuotXem)
                    .Take(5)
                    .ToListAsync();

                var theLoai = await _context.Loai
                    .AsNoTracking()
                    .ToListAsync();

                ViewBag.TopMonthly = topMonthly;
                ViewBag.TheLoai = theLoai;

                return View(truyen);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Detail error: {ex.Message}");
                return StatusCode(500);
            }
        }

        // GET /Truyen/DocChuong/5
        public async Task<IActionResult> DocChuong(int id)
        {
            await LoadCommonData();

            var chap = await _context.Chap
                .Include(c => c.Truyen)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (chap == null)
                return NotFound();

            // Chương trước & sau
            var allChaps = await _context.Chap
                .Where(c => c.TruyenId == chap.TruyenId)
                .OrderBy(c => c.SoChap)
                .Select(c => new { c.Id, c.SoChap })
                .ToListAsync();

            var idx = allChaps.FindIndex(c => c.Id == id);
            ViewBag.PrevChap = idx > 0 ? allChaps[idx - 1] : null;
            ViewBag.NextChap = idx < allChaps.Count - 1 ? allChaps[idx + 1] : null;
            ViewBag.AllChaps = allChaps;

            // VIP Check
            bool isLocked = false;
            if (chap.GiaTien > 0)
            {
                bool canRead = IsAdmin();
                if (!canRead)
                {
                    var uid = GetCurrentUserId();
                    if (uid != null)
                    {
                        canRead = await _context.PurchasedChapters.AnyAsync(p => p.UserId == uid.Value && p.ChapId == id);
                    }
                }
                isLocked = !canRead;
            }

            ViewBag.IsLocked = isLocked;
            if (isLocked)
            {
                chap.NoiDung = null; // Clear content on server side
            }

            return View(chap);
        }

        // GET /Truyen/Search?q=keyword
        public async Task<IActionResult> Search(string q = "", int page = 1)
        {
            try
            {
                await LoadCommonData();

                const int pageSize = 20;
                var query = _context.Truyen
                    .AsNoTracking()
                    .Include(t => t.TacGia)
                    .Include(t => t.TruyenLoais)!
                    .ThenInclude(tl => tl.Loai)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(q))
                    query = query.Where(t => t.Ten!.Contains(q) || (t.MoTa != null && t.MoTa.Contains(q)));

                var total = await query.CountAsync();
                var truyens = await query
                    .OrderByDescending(t => t.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var theLoai = await _context.Loai
                    .AsNoTracking()
                    .ToListAsync();

                ViewBag.Keyword = q;
                ViewBag.Page = page;
                ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
                ViewBag.Total = total;
                ViewBag.TheLoai = theLoai;
                return View(truyens);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Search error: {ex.Message}");
                return StatusCode(500);
            }
        }

        // GET /Truyen/TheLoai/5
        public async Task<IActionResult> TheLoai(int id, int page = 1)
        {
            try
            {
                await LoadCommonData();

                const int pageSize = 20;
                var loai = await _context.Loai.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
                if (loai == null) return NotFound();

                var query = _context.Truyen_Loai
                    .AsNoTracking()
                    .Where(tl => tl.LoaiId == id)
                    .Include(tl => tl.Truyen!.TacGia)
                    .Include(tl => tl.Truyen!.TruyenLoais!)
                    .ThenInclude(tl2 => tl2.Loai)
                    .Select(tl => tl.Truyen!);

                var total = await query.CountAsync();
                var truyens = await query
                    .OrderByDescending(t => t.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var theLoai = await _context.Loai
                    .AsNoTracking()
                    .ToListAsync();

                ViewBag.Loai = loai;
                ViewBag.Page = page;
                ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
                ViewBag.Total = total;
                ViewBag.TheLoai = theLoai;
                return View(truyens);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ TheLoai error: {ex.Message}");
                return StatusCode(500);
            }
        }
    }
}
