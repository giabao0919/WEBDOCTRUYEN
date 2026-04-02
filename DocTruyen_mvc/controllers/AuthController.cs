using DocTruyen.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using DocTruyen.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DocTruyen.Controllers
{
    public class AuthController : BaseController
    {
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration) : base(context)
        {
            _configuration = configuration;
        }


        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("authToken");
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult SetTokenCookie([FromBody] TokenRequest request)
        {
            if (!string.IsNullOrEmpty(request.Token))
            {
                Response.Cookies.Append("authToken", request.Token, new Microsoft.AspNetCore.Http.CookieOptions
                {
                    Path = "/",
                    HttpOnly = false,
                    Secure = true, // Must be true for HTTPS
                    SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });
                return Ok(new { Success = true });
            }
            return BadRequest();
        }

        [HttpGet]
        public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties { RedirectUri = Url.Action("GoogleResponse") };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync("External");
            if (!result.Succeeded)
                return RedirectToAction("Login");

            var email = result.Principal.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login");

            // Check if user exists
            var user = await _context.Users.FirstOrDefaultAsync(u => u.TaiKhoan == email);
            if (user == null)
            {
                user = new User
                {
                    TaiKhoan = email,
                    MatKhau = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()), // Random secure password
                    CapDo = 1
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }

            // Sign out from temporary external scheme
            await HttpContext.SignOutAsync("External");

            // Generate JWT and set cookie
            var token = GenerateJwtToken(user);
            Response.Cookies.Append("authToken", token, new CookieOptions
            {
                Path = "/",
                HttpOnly = false,
                Secure = true, // Must be true for HTTPS
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            return RedirectToAction("Index", "Home");
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var keyStr = jwtSettings["Key"] ?? "ThisIsAVerySecretKeyForJwtAuthenticationDoNotShare12345!@#";
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(keyStr));
            
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.TaiKhoan ?? ""),
                new Claim("Level", user.CapDo.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenString = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(tokenString);
        }

        public class TokenRequest
        {
            public string? Token { get; set; }
        }
    }
}