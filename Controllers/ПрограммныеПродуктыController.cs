using Microsoft.AspNetCore.Mvc;
using SoftwareAccounting.Models;

namespace SoftwareAccounting.Controllers
{
    public class ПрограммныеПродуктыController : Controller
    {
        private readonly КонтекстБД _context;

        public ПрограммныеПродуктыController(КонтекстБД context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.ПрограммныеПродукты.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ПрограммныйПродукт продукт)
        {
            _context.ПрограммныеПродукты.Add(продукт);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var продукт = _context.ПрограммныеПродукты.Find(id);
            if (продукт == null)
                return NotFound();

            _context.ПрограммныеПродукты.Remove(продукт);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
