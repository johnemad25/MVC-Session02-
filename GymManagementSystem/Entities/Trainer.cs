using GymManagementSystem.Entities.Enum;

namespace GymManagementSystem.Entities
{
    public class Trainer : GymUser
    {
        // CreateAt --> HireDate
        public Speciality Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; }

    }
}
