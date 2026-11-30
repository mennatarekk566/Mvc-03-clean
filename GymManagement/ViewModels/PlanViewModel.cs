namespace GymManagement.ViewModels
{
    // NOT SEEN IN VIDEO (file name only in Solution Explorer, Part 09). Stand-in for the Index page model.
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
