using GymSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels.Members
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Profile Photo is required.")]
        [Display(Name = "Profile Photo")]
        public IFormFile PhotoFile { get; set; } = default!;


        [Required(ErrorMessage = "This field is required")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "This field is required")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "This field is required")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "This field is required")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "This field is required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "This field is required")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "This field is required")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "This field is required")]
        public string Street { get; set; } = default!;
    }
}
