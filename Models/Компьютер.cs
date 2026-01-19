using System.ComponentModel.DataAnnotations;

namespace SoftwareAccounting.Models
{
    public class Компьютер
    {
        public int Id { get; set; }

        [Required]
        public string Владелец { get; set; }

        [Required]
        public string MacАдрес { get; set; }

        public DateTime ДатаПроверки { get; set; }

        public ICollection<УстановленноеПО> УстановленноеПО { get; set; }
    }
}
