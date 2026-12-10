using GymManagement.Entities.Enums;

namespace GymManagement.Entities
{
    public class Member : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Address Address { get; set; } = default!;
        public string? Photo { get; set; }
        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
