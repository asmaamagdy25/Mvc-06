using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Members
{
    public class UpdateMemberViewModel
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian mobile number")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Building number is required")]
        [RegularExpression(@"^[0-9 ]+$", ErrorMessage = "Building number must be numbers only")]
        [Display(Name = "Building Number")]
        public string BuildingNumber { get; set; } = default!;

        [Required(ErrorMessage = "Street is required")]
        [StringLength(100, ErrorMessage = "Street can't be longer than 100 characters")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, ErrorMessage = "City can't be longer than 100 characters")]
        public string City { get; set; } = default!;
    }
}
