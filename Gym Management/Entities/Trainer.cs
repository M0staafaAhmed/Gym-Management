using Gym_Management.Entities.Enums;

namespace Gym_Management.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }

        public ICollection<Session> Sessions { get; set; }
    }
}
