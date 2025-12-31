using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Car_Dealership.Pages
{
    public class DashboardModel : PageModel
    {
        public string Username { get; private set; }
        public string Position { get; private set; }

        private readonly ApplicationDbContext _context;

        public DashboardModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            Username = HttpContext.Session.GetString("Username");
            Position = HttpContext.Session.GetString("Position");

            if (string.IsNullOrEmpty(Username))
            {
                Response.Redirect("/Login"); // Redirect back if not logged in
            }
        }

        [BindProperty, Required]
        public string Firstname { get; set; }

        [BindProperty, Required]
        public string Lastname { get; set; }

        [BindProperty, Required]
        public string Department { get; set; }

        [BindProperty, Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page(); // Return back to form if validation fails
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(Password);

            var newStaff = new Staff
            {
                username = $"{Firstname}{Lastname}", // Ensuring it's not null
                hashword = hashedPassword,
                position = Department,
                email = $"{Firstname}.{Lastname}@{Department}.DougsTrucks.com",
                firstname = Firstname,
                lastname = Lastname
            };

            try
            {
                _context.Staff.Add(newStaff);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Database error: {ex.Message}");
                return Page();
            }

            return RedirectToPage("Dashboard");
        }
    }
}
