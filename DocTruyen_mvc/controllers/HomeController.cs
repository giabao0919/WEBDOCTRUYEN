using Microsoft.AspNetCore.Mvc;
using DocTruyen.Data;
using Microsoft.EntityFrameworkCore;

namespace DocTruyen.Controllers
{
    public class HomeController : BaseController
    {
        public HomeController(AppDbContext context) : base(context)
        {
        }

        public async Task<IActionResult> Index()
        {
            await LoadCommonData();

            // Truyện đề cử (Top - lượt view cao nhất)
            var featuredTruyens = await _context.Truyen
                .Include(t => t.TacGia)
                .Include(t => t.TruyenLoais)
                .ThenInclude(tl => tl.Loai)
                .OrderByDescending(t => t.LuotXem)
                .Take(12)
                .ToListAsync();

            // Mới cập nhật (Newest)
            var newestTruyens = await _context.Truyen
                .Include(t => t.TacGia)
                .Include(t => t.TruyenLoais)
                .ThenInclude(tl => tl.Loai)
                .OrderByDescending(t => t.Id)
                .Take(20)
                .ToListAsync();

            // Top tháng (lượt view cao nhất)
            ViewBag.TopMonthly = await _context.Truyen
                .OrderByDescending(t => t.LuotXem)
                .Take(10)
                .ToListAsync();

            // Danh sách thể loại
            ViewBag.TheLoai = await _context.Loai.ToListAsync();

            ViewData["FeaturedTruyens"] = featuredTruyens;
            ViewData["Truyens"] = newestTruyens;
            return View();
        }

        public async Task<IActionResult> LichSu()
        {
            await LoadCommonData();

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Redirect("/Auth/Login");
            }

            return View();
        }

        public async Task<IActionResult> TheoDoi()
        {
            await LoadCommonData();

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Redirect("/Auth/Login");
            }

            // Lấy danh sách theo dõi của user
            var favorites = await _context.Favorites
                .Include(f => f.Truyen!)
                    .ThenInclude(t => t.TacGia)
                .Include(f => f.Truyen!)
                    .ThenInclude(t => t.TruyenLoais)
                    .ThenInclude(tl => tl.Loai)
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.ThemLuc)
                .ToListAsync();

            ViewData["Favorites"] = favorites;
            return View();
        }

        public async Task<IActionResult> ThuVien()
        {
            await LoadCommonData();

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Redirect("/Auth/Login");
            }

            return View();
        }

        public async Task<IActionResult> Wallet()
        {
            await LoadCommonData();

            var userId = GetCurrentUserId();
            if (userId == null)
                return Redirect("/Auth/Login");

            ViewData["Title"] = "Ví tiền";
            return View();
        }

        public async Task<IActionResult> Notifications()
        {
            await LoadCommonData();

            var userId = GetCurrentUserId();
            if (userId == null)
                return Redirect("/Auth/Login");

            ViewData["Title"] = "Thông báo";
            return View();
        }
    }
}