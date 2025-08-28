using BlogPost.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BlogPost.Pages.Category
{
    [Authorize]
    public class IndexModel(AppDbContext _db, UserManager<AppUser> _userManager) : PageModel
    {
        public IEnumerable<CategoryEntity> Categories { get; set; } = new List<CategoryEntity>();

        [BindProperty]
        public string SearchText { get; set; } = "";

        public async Task OnGet()
        {
            var user = await GetAuthUser();
            Categories = await _db.Categories
                .Where(c => c.UserId == user.Id)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostSearch()
        {
            var keyword = SearchText?.Trim();
            var user = await GetAuthUser();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return RedirectToPage();
            }

            Categories = await _db.Categories
                .Where(c => c.UserId == user.Id &&
                            EF.Functions.Like(c.Name, $"%{keyword}%"))
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPost(int id)
        {
            var user = await GetAuthUser();

            var category = await _db.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == user.Id);

            if (category != null)
            {
                _db.Categories.Remove(category);
                await _db.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        private Task<AppUser> GetAuthUser()
        {
            return _userManager.GetUserAsync(User);
        }
    }
}