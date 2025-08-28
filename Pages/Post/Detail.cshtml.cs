using BlogPost.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BlogPost.Pages.Post
{
    [Authorize]
    public class DetailModel(AppDbContext _db) : PageModel
    {
        [BindProperty]
        public PostEntity? Post { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Post = await _db.Posts
                .Include(p => p.Category)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Post == null)
            {
                return NotFound(); // Or redirect to a custom "Not Found" page
            }

            return Page();
        }
    }
}