using DocTruyen.Data;
using DocTruyen.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocTruyen.Controllers.Api
{
    [Route("api/search")]
    [ApiController]
    public class SearchApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SearchApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string query, [FromQuery] string? sort = "views", [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Query parameter is required");
            }

            var truyenQuery = _context.Truyen.Where(t => t.Ten != null && t.Ten.Contains(query));

            // Sorting logic
            truyenQuery = sort switch
            {
                "az" => truyenQuery.OrderBy(t => t.Ten),
                "za" => truyenQuery.OrderByDescending(t => t.Ten),
                "newest" => truyenQuery.OrderByDescending(t => t.Id),
                "oldest" => truyenQuery.OrderBy(t => t.Id),
                _ => truyenQuery.OrderByDescending(t => t.LuotXem)
            };

            var truyens = await truyenQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new { truyens });
        }

        [HttpGet("suggestions")]
        public async Task<IActionResult> GetSuggestions([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return Ok(new List<object>());

            var suggestions = await _context.Truyen
                .Include(t => t.TruyenLoais)
                    .ThenInclude(tl => tl.Loai)
                .Where(t => t.Ten != null && t.Ten.Contains(q))
                .OrderByDescending(t => t.LuotXem)
                .Take(5)
                .Select(t => new {
                    id = t.Id,
                    ten = t.Ten,
                    anh = t.Anh,
                    loais = t.TruyenLoais.Select(tl => tl.Loai != null ? tl.Loai.Ten : "").ToList()
                })
                .ToListAsync();

            return Ok(suggestions);
        }
    }
}