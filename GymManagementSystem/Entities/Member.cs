using GymManagementSystem.Entities.Enum;

namespace GymManagementSystem.Entities
{
    public class Member : GymUser
    {
        // CreateAt --> DateTime
        public string? Photo { get; set; }



        public ICollection<MemberShip> Plans { get; set; }

    }
}
