namespace SoftwareAccounting.Models
{
    public class УстановленноеПО
    {
        public int Id { get; set; }

        public int КомпьютерId { get; set; }
        public Компьютер Компьютер { get; set; }

        public int? ПрограммныйПродуктId { get; set; }
        public ПрограммныйПродукт ПрограммныйПродукт { get; set; }

        public DateTime ДатаУстановки { get; set; }
        public ТипЛицензии ТипЛицензии { get; set; }
    }
}
