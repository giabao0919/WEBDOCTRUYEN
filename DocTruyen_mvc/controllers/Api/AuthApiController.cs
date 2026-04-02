using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace DocTruyen.Controllers.Api
{
    [Route("api/auth")]
    [ApiController]
    public class AuthApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthApiController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public class AuthDto
        {
            public string Acc { get; set; } = string.Empty;
            public string Pass { get; set; } = string.Empty;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] AuthDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Acc) || string.IsNullOrWhiteSpace(request.Pass))
            {
                return BadRequest("Tài khoản và mật khẩu không được để trống.");
            }

            // Check if user exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.TaiKhoan == request.Acc);
            if (existingUser != null)
            {
                return BadRequest("Tài khoản đã tồn tại.");
            }

            var newUser = new User
            {
                TaiKhoan = request.Acc,
                MatKhau = BCrypt.Net.BCrypt.HashPassword(request.Pass), // Hash password for security
                CapDo = 1 // Default level for normal user
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đăng ký thành công" });
        }



        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Acc) || string.IsNullOrWhiteSpace(request.Pass))
            {
                return BadRequest("Tài khoản và mật khẩu không được để trống.");
            }

            // Find user
            var user = await _context.Users.FirstOrDefaultAsync(u => u.TaiKhoan == request.Acc);
            
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Pass, user.MatKhau))
            {
                return Unauthorized("Tài khoản hoặc mật khẩu không chính xác.");
            }

            // Generate Token
            var token = GenerateJwtToken(user);

            return Ok(new { Token = token, Message = "Đăng nhập thành công" });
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
                Expires = DateTime.UtcNow.AddDays(7), // Token expires in 7 days
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
