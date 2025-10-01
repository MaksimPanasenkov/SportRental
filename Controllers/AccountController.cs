using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportRental.Data;
using SportRental.Services;
using System.Security.Claims;

namespace SportRental.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Profile()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new Exception("Id не найден в claims"));

            var activeRentals = _context.Rentals
                .Include(r => r.Equipment)
                .Where(r => r.UserId == userId && !r.isPaid)
                .ToList();

            var rentalHistory = _context.Rentals
                .Include(r => r.Equipment)
                .Where(r => r.UserId == userId && r.isPaid)
                .OrderByDescending(r => r.StartDate)
                .ToList();

            ViewBag.Active = activeRentals;
            ViewBag.History = rentalHistory;

            return View();
        }

        public IActionResult DownloadReceipt(int id)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new Exception("Id не найден в claims"));

            var rental = _context.Rentals
                .Include(r => r.Equipment)
                .Include(r => r.User)
                .FirstOrDefault(r => r.Id == id && r.UserId == userId);

            if (rental == null)
                return NotFound();

            var receiptGenerator = new ReceiptGenerator();
            var pdfBytes = receiptGenerator.Generate(rental);
            return File(pdfBytes, "application/pdf", $"Чек_аренды_{rental.Id}.pdf");
        }
    }
}
