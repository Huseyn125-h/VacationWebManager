using System.ComponentModel.DataAnnotations;

namespace VacationWebManager.Models
{
    public class Isci
    {
        [Key]
        public int Id { get; set; }
        public string AdSoyad { get; set; } = "";
        public int Limit { get; set; } = 30;
        public int Istifade { get; set; } = 0;
    }
}