using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;


        [Required(ErrorMessage = "Description is required")]
        [StringLength(200,MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 letters")]
        public string Description { get; set; } = default!;


        [Required(ErrorMessage = "Duration is Required")]
        [Range(1,365,ErrorMessage ="Duration Must be between 1 and 365 days")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }


        [Required(ErrorMessage = "Price is Required")]
        [Range(0.01,10000,ErrorMessage = "Price must be greater than 0")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
    }
}
