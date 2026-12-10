using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Sessions
{
    public class CreateSessionViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters")]
        public string Description { get; set; } = default!;

        [Range(1, int.MaxValue, ErrorMessage = "Please select a trainer")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start Date & Time")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End Date & Time")]
        public DateTime EndDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate <= DateTime.Now)
                yield return new ValidationResult("Start date must be in the future", [nameof(StartDate)]);

            if (EndDate <= StartDate)
                yield return new ValidationResult("End date must be after the start date", [nameof(EndDate)]);
        }
    }
}
