using Microsoft.EntityFrameworkCore;

namespace SoftwareAccounting.Models
{
    public class КонтекстБД : DbContext
    {
        public КонтекстБД(DbContextOptions<КонтекстБД> options)
            : base(options) { }

        public DbSet<Компьютер> Компьютеры { get; set; }
        public DbSet<ПрограммныйПродукт> ПрограммныеПродукты { get; set; }
        public DbSet<УстановленноеПО> УстановленноеПО { get; set; }
    }
}
