namespace GymSystem.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        public ICollection<Membership> MemberShips { get; set; } = new HashSet<Membership>();
    }
}
