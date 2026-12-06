using System.ComponentModel.DataAnnotations;

namespace Assinment_MVC3.Models
{
    public class SessionItemViewModel
    {
        public int Id { get; set; }

        public string Description { get; set; } = string.Empty;

        public string TrainerName { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int Capacity { get; set; }

        public string Status { get; set; } = string.Empty;

        public bool CanEdit => Status == "Upcoming";

        public bool CanDelete => Status != "Ongoing";
    }

    public class SessionFormViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Description must be 2 - 200 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Choose a trainer.")]
        [Display(Name = "Trainer")]
        public int? TrainerId { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        [Display(Name = "Start Date & Time")]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [Display(Name = "End Date & Time")]
        public DateTime? EndDate { get; set; }

        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25.")]
        public int Capacity { get; set; } = 10;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate is not null && StartDate.Value <= DateTime.Now)
            {
                yield return new ValidationResult("Start date must be in the future.", new[] { nameof(StartDate) });
            }

            if (StartDate is not null && EndDate is not null && EndDate.Value <= StartDate.Value)
            {
                yield return new ValidationResult("End date must be after the start date.", new[] { nameof(EndDate) });
            }
        }
    }
}
