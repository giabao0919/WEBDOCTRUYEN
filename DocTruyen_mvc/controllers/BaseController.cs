using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using DocTruyen.Data;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DocTruyen.Controllers
{
    public class BaseController : Controller
    {
        protected readonly AppDbContext _context;
        private static List<Models.Loai>? _cachedLoai = null;
        private static DateTime _cacheTime = DateTime.MinValue;
        private const int CACHE_DURATION_MINUTES = 60;

        public BaseController(AppDbContext context)
        {
            _context = context;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            SetViewBagCurrentUser();
        }

        protected void SetViewBagCurrentUser()
        {
            var userName = GetCurrentUserName();
            if (!string.IsNullOrEmpty(userName))
            {
                ViewBag.CurrentUser = userName;
                ViewBag.IsAuthenticated = true;
                ViewBag.IsAdmin = IsAdmin();

                // Fetch Wallet Balance
                var userId = GetCurrentUserId();
                if (userId != null)
                {
                    var balance = _context.Wallets
                        .AsNoTracking()
                        .Where(w => w.UserId == userId.Value)
                        .Select(w => w.SoDu)
                        .FirstOrDefault();
                    ViewBag.WalletBalance = balance;
                }
            }
        }

        protected bool IsAdmin()
        {
            // Kiểm tra JWT từ Authorization header
            var authHeader = Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length);
                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(token);
                    var levelClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "Level");
                    if (levelClaim != null && int.TryParse(levelClaim.Value, out var level))
                        return level >= 2;
                }
                catch { }
            }

            // Kiểm tra cookie
            if (Request.Cookies.TryGetValue("authToken", out var cookieToken))
            {
                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(cookieToken);
                    var levelClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "Level");
                    if (levelClaim != null && int.TryParse(levelClaim.Value, out var level))
                        return level >= 2;
                }
                catch { }
            }

            // Kiểm tra theo username "admin" (fallback)
            if (GetCurrentUserName() == "admin")
            {
                return true;
            }

            return false;
        }

        protected string? GetCurrentUserName()
        {
            // Kiểm tra JWT từ Authorization header
            var authHeader = Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length);
                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(token);
                    var userClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name || c.Type == "unique_name" || c.Type == "name");
                    if (userClaim != null)
                        return userClaim.Value;
                }
                catch { }
            }

            // Kiểm tra cookie
            if (Request.Cookies.TryGetValue("authToken", out var cookieToken))
            {
                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(cookieToken);
                    var userClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name || c.Type == "unique_name" || c.Type == "name");
                    if (userClaim != null)
                        return userClaim.Value;
                }
                catch { }
            }

            return null;
        }

        protected int? GetCurrentUserId()
        {
            // Kiểm tra JWT từ Authorization header
            var authHeader = Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length);
                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(token);
                    var idClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "nameid" || c.Type == "sub");
                    if (idClaim != null && int.TryParse(idClaim.Value, out var id))
                        return id;
                }
                catch { }
            }

            // Kiểm tra cookie
            if (Request.Cookies.TryGetValue("authToken", out var cookieToken))
            {
                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(cookieToken);
                    var idClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "nameid" || c.Type == "sub");
                    if (idClaim != null && int.TryParse(idClaim.Value, out var id))
                        return id;
                }
                catch { }
            }

            return null;
        }

        protected async Task LoadCommonData()
        {
            try
            {
                if (_cachedLoai != null && DateTime.UtcNow - _cacheTime < TimeSpan.FromMinutes(CACHE_DURATION_MINUTES))
                {
                    ViewBag.TheLoai = _cachedLoai;
                    return;
                }

                using (var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(15)))
                {
                    ViewBag.TheLoai = await _context.Loai.AsNoTracking().ToListAsync(cts.Token);
                    _cachedLoai = ViewBag.TheLoai as List<Models.Loai>;
                    _cacheTime = DateTime.UtcNow;
                }
            }
            catch (OperationCanceledException)
            {
                ViewBag.TheLoai = _cachedLoai ?? new List<Models.Loai>();
            }
            catch (Exception)
            {
                ViewBag.TheLoai = _cachedLoai ?? new List<Models.Loai>();
            }
        }
    }
}