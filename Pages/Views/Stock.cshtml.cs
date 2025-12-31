using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Car_Dealership.Pages.Views
{
    public class StockModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StockModel> _logger;

        // Constructor
        public StockModel(ILogger<StockModel> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Properties
        public IList<Stock> StockList { get; private set; } // Full Inventory List
        public IList<Stock> RandomCars { get; private set; } // Highlighted Random Cars

        /// <summary>
        /// Handles the initial GET request to load inventory and random cars.
        /// </summary>
        public async Task OnGetAsync()
        {
            // Load the full inventory
            StockList = await _context.Stock
                .Select(s => new Stock { model = s.model, make = s.make, year = s.year, price = s.price })
                .ToListAsync();

            // Fetch 3 random cars
            RandomCars = await _context.Stock
                .OrderBy(s => EF.Functions.Random())
                .Take(1)
                .ToListAsync();
        }

        /// <summary>
        /// Handles AJAX requests for filtering inventory dynamically.
        /// Returns filtered cars as JSON.
        /// </summary>
        /// <param name="make">Make filter</param>
        /// <param name="model">Model filter</param>
        /// <param name="year">Year filter</param>
        /// <param name="minPrice">Minimum price filter</param>
        /// <param name="maxPrice">Maximum price filter</param>
        /// <returns>JSON result of filtered cars</returns>
        public async Task<JsonResult> OnGetFilteredCarsAsync(
            string? make = null,
            string? model = null,
            int? year = null,
            decimal? minPrice = null,
            decimal? maxPrice = null)
        {
            // Queryable base for filters
            var query = _context.Stock.AsQueryable();

            // Apply Make Filter
            if (!string.IsNullOrWhiteSpace(make))
            {
                query = query.Where(s => s.make == make);
            }

            // Apply Model Filter
            if (!string.IsNullOrWhiteSpace(model))
            {
                query = query.Where(s => s.model == model);
            }

            // Apply Year Filter
            if (year.HasValue)
            {
                query = query.Where(s => s.year == year.Value);
            }

            // Apply Min Price Filter
            if (minPrice.HasValue)
            {
                query = query.Where(s => s.price >= minPrice.Value);
            }

            // Apply Max Price Filter
            if (maxPrice.HasValue)
            {
                query = query.Where(s => s.price <= maxPrice.Value);
            }

            // Fetch filtered cars
            var filteredCars = await query
                .Select(s => new Stock { model = s.model, make = s.make, year = s.year, price = s.price })
                .ToListAsync();

            // Return filtered inventory as JSON
            return new JsonResult(filteredCars);
        }
    }
}
