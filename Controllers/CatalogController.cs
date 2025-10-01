using Microsoft.AspNetCore.Mvc;
using SportRental.Data;
using Microsoft.EntityFrameworkCore;
using SportRental.Models;

namespace SportRental.Controllers
{
    public class CatalogController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CatalogController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var equipmentByCategory = _context.Equipments
                .Include(e => e.Category)
                .Where(e => e.AvailableCount > 0)
                .ToList()
                .GroupBy(e => e.Category.Name)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var item in equipmentByCategory)
            {
                Console.WriteLine(item.Value);
            }
            return View(equipmentByCategory);
        }

        [HttpGet]
        public IActionResult GetBikeDetails(int id)
        {
            var bike = _context.Equipments.Include(e => e.Category).FirstOrDefault(e => e.Id == id);
            if (bike == null)
                return NotFound();

            return PartialView("_BikeDetailsPartial", bike);
        }
    }
}
