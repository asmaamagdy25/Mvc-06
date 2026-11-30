namespace GymManagement.Entities
{

    public class Member : BaseEntity
    {
        public string Name { get; set; } = default!;
        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
