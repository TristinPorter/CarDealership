using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Car_Dealership.Pages
{
    public class ProfileModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ProfileModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Staff LoggedInUser { get; private set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Retrieve username from session
            string username = HttpContext.Session.GetString("Username");

            // If not logged in, redirect to login page
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/Login");
            }

            // Find the user based on their username
            LoggedInUser = await _context.Staff.FirstOrDefaultAsync(s => s.username == username);

            // If user doesn't exist, redirect to login
            if (LoggedInUser == null)
            {
                return RedirectToPage("/Login");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostLogoutAsync()
        {
            // Clear session data
            HttpContext.Session.Clear();

            // Redirect to login page
            return RedirectToPage("/Login");
        }
    }
}
