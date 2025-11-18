using System.ComponentModel.DataAnnotations;

namespace CarWashSystem.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Required]
        [Display(Name = "Duration (Minutes)")]
        public int DurationMinutes { get; set; }

        public bool IsActive { get; set; }
    }
}