using GymManagement.Entities;

namespace GymManagement.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default); // inferred from Part 07 usage
        Task<int> UpdateAsync(CancellationToken ct = default);            // inferred from Part 07 usage
    }
}
