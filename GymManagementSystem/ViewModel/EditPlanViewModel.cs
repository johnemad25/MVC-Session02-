using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModel
{
    public class EditPlanViewModel
    {
        [Display(Name = "Name")]
        [Required(ErrorMessage = "Plan Name is required.")]
        public string PlanName { get; set; }


        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "DurationDays is required.")]
        [Range(1, 365, ErrorMessage = "DurationDays must be between 1 and 365.")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 10000, ErrorMessage = "Price must be greater than 0.")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

    }
}
