using System.ComponentModel.DataAnnotations;

namespace Assinment_MVC3.Models
{
    public class LookupItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }

    public class MembershipRowViewModel
    {
        public int Id { get; set; }

        public string MemberName { get; set; } = string.Empty;

        public string? MemberPhoto { get; set; }

        public string PlanName { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public int DaysLeft { get; set; }

        public int Progress { get; set; }

        public bool CanCancel { get; set; }
    }

    public class CreateMembershipViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Choose a member.")]
        [Display(Name = "Member")]
        public int? MemberId { get; set; }

        [Required(ErrorMessage = "Choose a plan.")]
        [Display(Name = "Plan")]
        public int? PlanId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start date")]
        public DateTime? StartDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate is not null && StartDate.Value.Date < DateTime.Today)
            {
                yield return new ValidationResult("Start date can't be in the past.", new[] { nameof(StartDate) });
            }
        }
    }
}
