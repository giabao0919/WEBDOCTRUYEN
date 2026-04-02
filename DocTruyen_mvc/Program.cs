using Microsoft.AspNetCore.HttpOverrides;
using DocTruyen.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Microsoft.AspNetCore.Authentication.OAuth;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Cấu hình Encoding cho Tiếng Việt ---
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// --- 2. Cấu hình Forwarded Headers (DÀNH CHO DEV TUNNELS) ---
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    // Phải có XForwardedHost để ứng dụng biết tên miền thực là .devtunnels.ms
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor 
                             | ForwardedHeaders.XForwardedProto 
                             | ForwardedHeaders.XForwardedHost;
    
    // Xóa các giới hạn để chấp nhận Header từ Tunnel
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// --- 3. Cấu hình Cookie Policy (SAMESITE=NONE) ---
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.CheckConsentNeeded = context => false;
    options.MinimumSameSitePolicy = SameSiteMode.None; // Bắt buộc để Google Auth hoạt động
});

// --- 4. Database & Controllers ---
builder.Services.AddControllersWithViews(options =>
{
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Giá trị không được để trống");
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// --- 5. Swagger & CORS ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DocTruyen API", Version = "v1" });
});
builder.Services.AddCors();

// --- 6. AUTHENTICATION (JWT + GOOGLE) ---
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"] ?? "SecretKey12345678901234567890");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = true;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"]
    };
})
.AddCookie("External", options =>
{
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Luôn dùng Secure cho HTTPS
    options.Cookie.IsEssential = true;
})
.AddGoogle(options =>
{
    var googleSection = builder.Configuration.GetSection("Authentication:Google");
    options.ClientId = googleSection["ClientId"];
    options.ClientSecret = googleSection["ClientSecret"];
    options.SignInScheme = "External";

    // 1. Cấu hình Cookie cực kỳ nới lỏng để tránh Correlation Failed
    options.CorrelationCookie.Name = "Google-Correlation-Cookie"; // Đổi tên để tránh trùng lặp
    options.CorrelationCookie.HttpOnly = true;
    options.CorrelationCookie.SameSite = SameSiteMode.None;
    options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;

    options.Events = new OAuthEvents
    {
        OnRedirectToAuthorizationEndpoint = context =>
        {
            // 2. LẤY LINK TUNNEL CỦA BẢO (KHÔNG CÓ DẤU / Ở CUỐI)
            string tunnelHost = "6fhwvwsl-7121.asse.devtunnels.ms";
            
            // 3. TỰ XÂY DỰNG LINK REDIRECT_URI MỘT CÁCH THỦ CÔNG
            // Link này PHẢI KHỚP 100% với Google Console
            string redirectUri = $"https://{tunnelHost}/signin-google";

            // 4. THAY THẾ TRONG QUERY STRING GỬI SANG GOOGLE
            var newRedirectUrl = context.RedirectUri.Replace(
                context.Request.Host.Value, 
                tunnelHost
            ).Replace("http://", "https://");

            // Ép xóa Port nếu nó còn kẹt lại
            newRedirectUrl = newRedirectUrl.Replace(":7121", "");

            Console.WriteLine($"[FINAL TEST] Gửi sang Google link này: {newRedirectUrl}");
            
            context.Response.Redirect(newRedirectUrl);
            return Task.CompletedTask;
        }
    };
});

var app = builder.Build();

// --- 7. PIPELINE MIDDLEWARE (THỨ TỰ LÀ CHÌA KHÓA) ---

// PHẢI LÀ ĐẦU TIÊN: Xử lý thông tin từ Tunnel gửi về
app.UseForwardedHeaders();

// Ép buộc mọi request bên trong ứng dụng nhận diện là HTTPS
app.Use((context, next) =>
{
    context.Request.Scheme = "https";
    return next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "DocTruyen API v1"));
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// CORS đặt sau Routing
app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

// CookiePolicy phải đặt TRƯỚC Authentication
app.UseCookiePolicy();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();