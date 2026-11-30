using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        // Constructor injection (exact frame NOT SEEN; this is the pattern used in Part 06/07 for MembershipRepository).
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Plans.ToListAsync(ct);
    }
}
