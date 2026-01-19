namespace SoftwareAccounting.Models
{
    public class ПрограммныйПродукт
    {
        public int Id { get; set; }
        public string Название { get; set; }
        public string ТипПО { get; set; }
        public ТипЛицензии ТипЛицензии { get; set; }
    }
}
