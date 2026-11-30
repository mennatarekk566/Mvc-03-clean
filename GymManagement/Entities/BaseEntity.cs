namespace GymManagement.Entities
{
    // PARTLY SEEN: UpdatedAt is seen in Part 07. Id / CreatedAt are NOT SEEN, assumed.
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
