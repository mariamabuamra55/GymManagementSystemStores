using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemStores.ViewModels.MemberViewModel
{
    public class UpdateMemberViewModel
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100, ErrorMessage = "Email must be less than 100 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone number is required.")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid,Phone number Must be a valid Egyptian phone number.")]

        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Building number is required.")]
        [Range(1, 9999, ErrorMessage = "Building number must be a valid range.")]
        [Display(Name = "Building NO.")]
        public int BuildingNumber { get; set; } = default!;

        [Required(ErrorMessage = "Street is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contain letters and spaces.")]
        public string? Street { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "City must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces.")]
        public string? City { get; set; }
    }

    }
