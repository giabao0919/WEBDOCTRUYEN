using DocTruyen.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using DocTruyen.Controllers;

namespace DocTruyen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[action]")]
    public class AdminController : BaseController
    {
        public AdminController(AppDbContext context) : base(context)
        {
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            // Access control
            if (!IsAdmin())
            {
                // Not admin -> redirect to home
                context.Result = new RedirectResult("/Home/Index");
            }
        }

        public IActionResult Index() => View();
        public IActionResult Truyens() => View();
        public IActionResult Chaps() => View();
        public IActionResult Loais() => View();
        public IActionResult TacGias() => View();
        public IActionResult Users() => View();
        public IActionResult NhomDich() { ViewData["Title"] = "Quản lý Nhóm Dịch"; return View(); }
        public IActionResult Comments() { ViewData["Title"] = "Quản lý Bình Luận"; return View(); }
        public IActionResult Ratings() { ViewData["Title"] = "Quản lý Đánh Giá"; return View(); }
        public IActionResult Notifications() { ViewData["Title"] = "Quản lý Thông Báo"; return View(); }
        public IActionResult Transactions() { ViewData["Title"] = "Quản lý Nạp Coin"; return View(); }
    }
}
