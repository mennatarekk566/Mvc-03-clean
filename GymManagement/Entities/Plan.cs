namespace GymManagement.Entities
{
    // SEEN in Part 07 (property list). Name/Description/DurationDays/Price/IsActive/PlanSubscriptions.
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Membership> PlanSubscriptions { get; set; } = new List<Membership>();
    }
}
