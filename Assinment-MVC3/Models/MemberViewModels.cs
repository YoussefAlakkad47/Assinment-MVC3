using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Assinment_MVC3.Models
{
    public class MemberViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public string? Photo { get; set; }
    }

    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string? PlanName { get; set; }

        public string? MembershipStatus { get; set; }

        public string? MembershipStartDate { get; set; }

        public string? MembershipEndDate { get; set; }
    }

    public class CreateMemberViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2 - 50 characters.")]
        [Display(Name = "Full name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email is not valid.")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required.")]
        [Phone(ErrorMessage = "Phone is not valid.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must start with 010, 011, 012, or 015 and be 11 digits.")]
        [Display(Name = "Phone")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public Gender? Gender { get; set; }

        [Required(ErrorMessage = "Building number is required.")]
        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only.")]
        [StringLength(20, MinimumLength = 1)]
        [Display(Name = "Building No.")]
        public string BuildingNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Street is required.")]
        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only.")]
        [StringLength(100, MinimumLength = 1)]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only.")]
        [StringLength(50, MinimumLength = 1)]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Photo")]
        public IFormFile? PhotoFile { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateOfBirth is null)
            {
                yield break;
            }

            if (DateOfBirth.Value.Date >= DateTime.Today || DateOfBirth.Value.Year < 1900)
            {
                yield return new ValidationResult("Date of birth must be in the past.", new[] { nameof(DateOfBirth) });
            }
        }
    }

    public class UpdateMemberViewModel
    {
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email is not valid.")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required.")]
        [Phone(ErrorMessage = "Phone is not valid.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must start with 010, 011, 012, or 015 and be 11 digits.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Building number is required.")]
        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only.")]
        [StringLength(20, MinimumLength = 1)]
        [Display(Name = "Building No.")]
        public string BuildingNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Street is required.")]
        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only.")]
        [StringLength(100, MinimumLength = 1)]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only.")]
        [StringLength(50, MinimumLength = 1)]
        public string City { get; set; } = string.Empty;

        public string? ExistingPhoto { get; set; }

        [Display(Name = "Photo")]
        public IFormFile? PhotoFile { get; set; }
    }

    public class DeleteMemberViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? PlanName { get; set; }

        public string? Photo { get; set; }
    }
}
