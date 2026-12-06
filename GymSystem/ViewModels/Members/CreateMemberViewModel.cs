using GymSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels.Members
{
    public class CreateMemberViewModel
    {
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
