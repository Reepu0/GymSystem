using System.ComponentModel.DataAnnotations;

namespace GymSystem.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool isActive { get; set; }
        

        public ICollection<Membership> MemberShips { get; set; } = new HashSet<Membership>();
    }
}
