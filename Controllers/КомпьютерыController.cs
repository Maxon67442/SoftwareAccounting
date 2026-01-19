using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoftwareAccounting.Models;

namespace SoftwareAccounting.Controllers
{
    public class КомпьютерыController : Controller
    {
        private readonly КонтекстБД _context;

        public КомпьютерыController(КонтекстБД context)
        {
            _context = context;
        }

        public IActionResult Index(string sort)
        {
            var компьютеры = _context.Компьютеры
                .Include(c => c.УстановленноеПО)
                .ThenInclude(p => p.ПрограммныйПродукт)
                .AsQueryable();

            switch (sort)
            {
                case "owner":
                    компьютеры = компьютеры.OrderBy(c => c.Владелец);
                    break;

                case "mac":
                    компьютеры = компьютеры.OrderBy(c => c.MacАдрес);
                    break;

                case "date":
                    компьютеры = компьютеры.OrderByDescending(c => c.ДатаПроверки);
                    break;

                case "software":
                    компьютеры = компьютеры.OrderBy(c =>
                        c.УстановленноеПО
                            .Select(p => p.ПрограммныйПродукт.Название)
                            .FirstOrDefault());
                    break;

                case "license":
                    компьютеры = компьютеры.OrderBy(c =>
                        c.УстановленноеПО
                            .Select(p => p.ТипЛицензии)
                            .FirstOrDefault());
                    break;
            }

            return View(компьютеры.ToList());
        }


        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Delete(int id)
        {
            var компьютер = _context.Компьютеры
                .Include(c => c.УстановленноеПО)
                .FirstOrDefault(c => c.Id == id);

            if (компьютер == null)
                return NotFound();

            _context.УстановленноеПО.RemoveRange(компьютер.УстановленноеПО);
            _context.Компьютеры.Remove(компьютер);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Create(Компьютер компьютер)
        {
            компьютер.ДатаПроверки = DateTime.Now;
            _context.Компьютеры.Add(компьютер);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Паспорт(int id)
        {
            var компьютер = _context.Компьютеры
                .Include(c => c.УстановленноеПО)
                .ThenInclude(p => p.ПрограммныйПродукт)
                .FirstOrDefault(c => c.Id == id);

            if (компьютер == null)
                return NotFound();

            return View(компьютер);
        }
    }
}
