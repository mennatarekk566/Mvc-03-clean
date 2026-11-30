namespace GymManagement.Entities
{
    // NOT SEEN IN VIDEO: only the file name appears in Solution Explorer.
    public class Member : BaseEntity
    {
        public string Name { get; set; } = default!;
        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
