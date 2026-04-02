using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;

namespace DocTruyen.Controllers.Api
{
    [Route("api/upload")]
    [ApiController]
    [Authorize]
    public class UploadApiController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public UploadApiController(IWebHostEnvironment env)
        {
            _env = env;
        }

        private bool IsAdminUser()
        {
            // Consistent with other admin checks
            var userName = User.Identity?.Name;
            if (userName == "admin") return true;

            var levelClaim = User.FindFirst("Level")?.Value;
            return int.TryParse(levelClaim, out var level) && level >= 2;
        }

        [HttpPost("chapter-images")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> UploadChapterImages([FromForm] List<IFormFile> files, [FromQuery] int? truyenId, [FromQuery] string? truyenName, [FromQuery] string? chapNumber)
        {
            if (!IsAdminUser()) return Forbid();
            if (files == null || files.Count == 0) return BadRequest(new { Message = "Không có file nào được tải lên." });

            string safeTruyenName = string.IsNullOrWhiteSpace(truyenName) ? (truyenId?.ToString() ?? "shared") : truyenName.Trim();
            string safeChapName = string.IsNullOrWhiteSpace(chapNumber) ? "chuong_chung" : $"chuong {chapNumber.Trim()}";

            foreach (var c in Path.GetInvalidFileNameChars())
            {
                safeTruyenName = safeTruyenName.Replace(c.ToString(), "");
                safeChapName = safeChapName.Replace(c.ToString(), "");
            }

            string subPath = Path.Combine(safeTruyenName, safeChapName);
            var uploadPath = Path.Combine(_env.WebRootPath, "images", "chuong", subPath);
            
            Console.WriteLine($"📥 Uploading {files.Count} files for truyenId: {truyenId ?? 0} to {uploadPath}");
            
            string urlSubPath = subPath.Replace("\\", "/");
            return await SaveFiles(files, uploadPath, $"/images/chuong/{urlSubPath}/");
        }

        [HttpPost("story-cover")]
        public async Task<IActionResult> UploadStoryCover([FromForm] IFormFile file, [FromQuery] string? storyName)
        {
            if (!IsAdminUser()) return Forbid();
            if (file == null || file.Length == 0) return BadRequest(new { Message = "Không có file nào được tải lên." });

            string safeStoryName = Slugify(storyName);
            var uploadPath = Path.Combine(_env.WebRootPath, "images", "avatar_truyen", safeStoryName);
            
            // For covers, we prefer a single file name matched to the story
            string extension = Path.GetExtension(file.FileName).ToLower();
            string fileName = $"{safeStoryName}{extension}";
            
            if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
            var filePath = Path.Combine(uploadPath, fileName);
            
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new { url = $"/images/avatar_truyen/{safeStoryName}/{fileName}" });
        }

        [HttpPost("author-avatar")]
        public async Task<IActionResult> UploadAuthorAvatar([FromForm] IFormFile file, [FromQuery] string? authorName)
        {
            if (!IsAdminUser()) return Forbid();
            if (file == null || file.Length == 0) return BadRequest(new { Message = "Không có file nào được tải lên." });

            string safeAuthorName = Slugify(authorName);
            var uploadPath = Path.Combine(_env.WebRootPath, "images", "avatar_tacgia", safeAuthorName);
            
            // For authors, we prefer a single file name matched to the author
            string extension = Path.GetExtension(file.FileName).ToLower();
            string fileName = $"{safeAuthorName}{extension}";

            if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new { url = $"/images/avatar_tacgia/{safeAuthorName}/{fileName}" });
        }

        [HttpPost("delete-images")]
        public IActionResult DeleteImages([FromBody] List<string> urls)
        {
            if (!IsAdminUser()) return Forbid();
            if (urls == null || urls.Count == 0) return Ok(new { message = "Không có ảnh để xóa." });

            int deleted = 0;
            foreach (var url in urls)
            {
                if (url.StartsWith("/images/chuong/"))
                {
                    try
                    {
                        var relativePath = url.Substring(1).Replace("/", "\\");
                        var physicalPath = Path.Combine(_env.WebRootPath, relativePath);
                        if (System.IO.File.Exists(physicalPath))
                        {
                            System.IO.File.Delete(physicalPath);
                            deleted++;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Delete Image Error: {ex.Message}");
                    }
                }
            }
            return Ok(new { message = $"Đã xóa {deleted} ảnh khỏi luồng tạm." });
        }

        private async Task<IActionResult> SaveFiles(List<IFormFile> files, string uploadPath, string urlPrefix)
        {
            try
            {
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var uploadedUrls = new List<string>();
                int fileIndex = 1;
                
                // Find highest existing numeric file name to continue sequence
                if (Directory.Exists(uploadPath))
                {
                    var existingFiles = Directory.GetFiles(uploadPath);
                    foreach (var f in existingFiles)
                    {
                        var name = Path.GetFileNameWithoutExtension(f);
                        if (int.TryParse(name, out int num))
                        {
                            if (num >= fileIndex) fileIndex = num + 1;
                        }
                    }
                }

                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        var extension = Path.GetExtension(file.FileName).ToLower();
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                        if (!allowedExtensions.Contains(extension)) continue;

                        string fileName;
                        string filePath;
                        // Use strict numbering for clean URLs
                        do {
                            fileName = $"{fileIndex}{extension}";
                            filePath = Path.Combine(uploadPath, fileName);
                            fileIndex++;
                        } while (System.IO.File.Exists(filePath));

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        uploadedUrls.Add($"{urlPrefix}{fileName}");
                    }
                }
                return Ok(new { urls = uploadedUrls });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ SaveFiles Error: {ex.Message}");
                return StatusCode(500, new { Message = "Lỗi server khi tải ảnh lên.", Error = ex.Message });
            }
        }
        private string Slugify(string? text)
        {
            if (string.IsNullOrEmpty(text)) return "others";
            
            // Remove accents
            string str = text.Normalize(System.Text.NormalizationForm.FormD);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (char c in str)
            {
                System.Globalization.UnicodeCategory uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            str = sb.ToString().Normalize(System.Text.NormalizationForm.FormC).ToLower();

            // Replace spaces and special chars with underscores
            System.Text.StringBuilder result = new System.Text.StringBuilder();
            bool lastCharWasUnderscore = false;

            foreach (char c in str)
            {
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                {
                    result.Append(c);
                    lastCharWasUnderscore = false;
                }
                else if (c == ' ' || c == '-' || c == '_')
                {
                    if (!lastCharWasUnderscore)
                    {
                        result.Append('_');
                        lastCharWasUnderscore = true;
                    }
                }
            }

            return result.ToString().Trim('_');
        }
    }
}
