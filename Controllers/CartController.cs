using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportRental.Data;
using SportRental.Helpers;
using SportRental.Models;
using SportRental.Models.DTOs;
using System.Security.Claims;

namespace SportRental.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart([FromBody] AddToCartDto model)
        {
            var bike = _context.Equipments.FirstOrDefault(e => e.Id == model.EquipmentId);
            if (bike == null)
                return NotFound();

            if (!TimeSpan.TryParse(model.StartTime, out var startTime))
                return BadRequest("Invalid start time format");

            var pricePerHour = bike.PricePerDay / 24;
            var totalPrice = Math.Round(pricePerHour * model.DurationHours, 2);

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            cart.Add(new CartItem
            {
                EquipmentId = bike.Id,
                Name = bike.Name,
                ImagePath = bike.ImagePath,
                RentalDate = model.RentalDate,
                StartTime = startTime,
                DurationHours = model.DurationHours,
                Price = totalPrice
            });

            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return Ok(new { count = cart.Count });
        }

        [HttpPost]
        public IActionResult Remove(int equipmentId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            var itemToRemove = cart.First(c => c.EquipmentId == equipmentId);
            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
            }
            else
            {
                throw new NullReferenceException();
            }
            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult GetCount()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            return Json(new { count = cart.Count });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new Exception("Id не найден в claims"));
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            if (!cart.Any())
                return BadRequest("Корзина пуста");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
                return BadRequest();

            foreach (var item in cart)
            {
                var equipment = await _context.Equipments.FindAsync(item.EquipmentId);
                if (equipment == null || equipment.AvailableCount <= 0)
                    return BadRequest($"Инвентарь недоступен: {item.Name}");

                var startDate = item.RentalDate.Date + item.StartTime;
                var endDate = startDate.AddHours(item.DurationHours);

                var rental = new Rental
                {
                    UserId = user.Id,
                    EquipmentId = equipment.Id,
                    StartDate = startDate,
                    EndDate = endDate,
                    isPaid = false,
                    isIssued = false,
                    Equipment = equipment,
                    User = user
                };
                rental.UpdateTotalPrice();

                equipment.AvailableCount--;

                _context.Rentals.Add(rental);
            }

            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Profile", "Account");
        }

    }
}
