using BlogPost.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BlogPost.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly AppDbContext _db;

        public IEnumerable<PostEntity> Posts { get; set; } = new List<PostEntity>();

        [BindProperty]
        public string SearchText { get; set; } = "";

        public IndexModel(ILogger<IndexModel> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task OnGet()
        {
            Posts = await _db.Posts
                .Include(p => p.Category)
                .Include(p => p.Tags)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostSearch()
        {
            var keyword = SearchText?.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return RedirectToPage();
            }

            Posts = await _db.Posts
                .Include(p => p.Category)
                .Include(p => p.Tags)
                .Where(p => EF.Functions.Like(p.Title, $"%{keyword}%") ||
                            EF.Functions.Like(p.Content, $"%{keyword}%"))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Page();
        }
    }
}