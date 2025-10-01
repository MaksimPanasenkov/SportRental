using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportRental.Data;

namespace SportRental.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            var activeRentals = _context.Rentals
                .Include(r => r.Equipment)
                .Include(r => r.User)
                .Where(r => !r.isPaid || !r.isIssued)
                .ToList();

            var historyRentals = _context.Rentals
                .Include(r => r.Equipment)
                .Include(r => r.User)
                .Where(r => r.isPaid && r.isIssued)
                .OrderByDescending(r => r.StartDate)
                .ToList();

            ViewBag.Active = activeRentals;
            ViewBag.History = historyRentals;

            return View();
        }

        [HttpPost]
        public IActionResult MarkAsIssued(int id)
        {
            var rental = _context.Rentals.FirstOrDefault(r => r.Id == id);
            if (rental == null) return NotFound();

            rental.StartDate = DateTime.Now;
            rental.isIssued = true;
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult MarkAsPaid(int id)
        {
            var rental = _context.Rentals.FirstOrDefault(r => r.Id == id);
            if (rental == null) return NotFound();

            rental.isPaid = true;
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult CalculateTotal(int id)
        {
            var rental = _context.Rentals.Include(r => r.Equipment).FirstOrDefault(r => r.Id == id);
            if (rental == null) return NotFound();

            rental.EndDate = DateTime.Now;
            rental.UpdateTotalPrice();
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }
    }
}
