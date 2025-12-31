using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Car_Dealership.Pages
{
    public class InventoryModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public InventoryModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Stock CarDetails { get; private set; } // Car details for the page

        [BindProperty(SupportsGet = true)]
        public string CarName { get; set; } // Parameter from the URL

        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(CarName))
            {
                return NotFound("Car not specified.");
            }

            // Retrieve car details from the database based on the CarName
            CarDetails = await _context.Stock
                .Where(s => s.model == CarName)
                .Select(s => new Stock
                {
                    make = s.make,
                    model = s.model,
                    year = s.year,
                    price = s.price,
                    mileage = s.mileage,
                    color = s.color,
                    drivetrain = s.drivetrain,
                    fuel_type = s.fuel_type,
                    in_stock_count = s.in_stock_count,
                    condition = s.condition,
                    transmission = s.transmission,
                })
                .FirstOrDefaultAsync();

            if (CarDetails == null)
            {
                return NotFound("Car not found.");
            }

            return Page();
        }
    }
}
