using System.ComponentModel.DataAnnotations;

namespace Assinment_MVC3.Models
{
    public class UpdatePlanViewModel
    {
        // Posted with the form. Plan names are display-only and are not saved.
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationDays { get; set; }

        [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Price must be at least 0.01.")]
        public decimal Price { get; set; }
    }
}
