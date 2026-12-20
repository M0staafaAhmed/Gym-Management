using System.ComponentModel.DataAnnotations;

namespace Gym_Management.ViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Name")]
        [Required(ErrorMessage = "Plan name is required.")]

        public string PlanName { get; set; }
        [Required(ErrorMessage = "Plan price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]        
        public decimal Price { get; set; }
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        [Required(ErrorMessage = "Plan duration is required.")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Plan description is required.")]
        [StringLength(200,MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters.")]
        public string Description { get; set; }
    }
}
