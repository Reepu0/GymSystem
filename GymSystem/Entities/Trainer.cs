using GymSystem.Entities.Enums;

namespace GymSystem.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; } = default!;
        public Speciality Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}
