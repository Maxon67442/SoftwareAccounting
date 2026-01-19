using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoftwareAccounting.Models;

namespace SoftwareAccounting.Controllers
{
    public class ОтчётыController : Controller
    {
        private readonly КонтекстБД _context;

        public ОтчётыController(КонтекстБД context)
        {
            _context = context;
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
