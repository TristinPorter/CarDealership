using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Car_Dealership.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public LoginModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; private set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var staff = await _context.Staff.FirstOrDefaultAsync(s => s.username == Username);

            if (staff != null && BCrypt.Net.BCrypt.Verify(Password, staff.hashword))
            {
                // Clear previous session data to prevent lingering role issues
                HttpContext.Session.Clear();

                // Assign new session data
                HttpContext.Session.SetString("Username", staff.username);
                HttpContext.Session.SetString("Position", staff.position);

                // Create authentication claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, staff.username),
                    new Claim(ClaimTypes.Role, staff.position)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                // Sign in with new credentials
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // Redirect users properly based on role
                return staff.position == "IT"
                    ? Redirect("/IT")   // IT staff go to /IT
                    : Redirect("/Dashboard");  // Admin & User go to /Dashboard
            }
            else
            {
                ErrorMessage = "Invalid username or password.";
                return Page();
            }
        }
    }
}
