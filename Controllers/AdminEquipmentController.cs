using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SportRental.Data;
using SportRental.Models;

namespace SportRental.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminEquipmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminEquipmentController(ApplicationDbContext context)
        {
            _context = context;
        }
        private void PopulateCategories()
        {
            var categories = _context.Categories.ToList();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }
        public IActionResult Index()
        {
            var equipments = _context.Equipments.ToList();
            return View(equipments);
        }

        public IActionResult Create()
        {
            PopulateCategories();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Equipment equipment)
        {
            if (ModelState.IsValid)
            {
                _context.Equipments.Add(equipment);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(equipment);
        }

        public IActionResult Edit(int id)
        {
            var equipment = _context.Equipments.Find(id);
            if (equipment == null)
                return NotFound();

            PopulateCategories();
            return View(equipment);
        }

        [HttpPost]
        public IActionResult Edit(Equipment equipment)
        {
            if (ModelState.IsValid)
            {
                _context.Equipments.Update(equipment);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(equipment);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var item = _context.Equipments.Find(id);
            if (item != null)
            {
                _context.Equipments.Remove(item);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
