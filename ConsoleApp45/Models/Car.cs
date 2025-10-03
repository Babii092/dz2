using System.ComponentModel.DataAnnotations;

namespace ConsoleApp45.Models
{
    public class Car
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Brand { get; set; }
        [Required]
        [StringLength(50)]
        public string Model { get; set; }
        [Range(1900, 2100)]
        public int Year { get; set; }
        [Required]
        [StringLength(17, MinimumLength = 17)]
        public string VIN { get; set; }
    }
}
