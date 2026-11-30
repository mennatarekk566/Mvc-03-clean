using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;

namespace GymManagement.Repositories.Classes
{
    // SEEN briefly in Part 03 (a fake repository used to show why we depend on the interface).
    // Body NOT SEEN IN VIDEO: stand-in returning fixed data.
    public class TestPlanRepository : IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            IEnumerable<Plan> plans = new List<Plan>
            {
                new Plan { Id = 1, Name = "Test Plan", Description = "Fake data", DurationDays = 30, Price = 100, IsActive = true }
            };
            return Task.FromResult(plans);
        }
    }
}
