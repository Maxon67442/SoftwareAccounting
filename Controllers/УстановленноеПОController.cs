using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoftwareAccounting.Models;

namespace SoftwareAccounting.Controllers
{
    public class УстановленноеПОController : Controller
    {
        private readonly КонтекстБД _context;

        public УстановленноеПОController(КонтекстБД context)
        {
            _context = context;
        }

        public IActionResult Create(int компьютерId)
        {
            ViewBag.ПрограммныеПродукты = new SelectList(
                _context.ПрограммныеПродукты, "Id", "Название");

            return View(new УстановленноеПО
            {
                КомпьютерId = компьютерId,
                ДатаУстановки = DateTime.Now
            });
        }

        [HttpPost]
        public IActionResult Create(УстановленноеПО po)
        {
            _context.УстановленноеПО.Add(po);
            _context.SaveChanges();

            return RedirectToAction("Паспорт", "Компьютеры",
                new { id = po.КомпьютерId });
        }

        public IActionResult Delete(int id)
        {
            var po = _context.УстановленноеПО.Find(id);
            int компьютерId = po.КомпьютерId;
            _context.УстановленноеПО.Remove(po);
            _context.SaveChanges();
            return RedirectToAction("Паспорт", "Компьютеры", new { id = компьютерId });
        }
    }
}
