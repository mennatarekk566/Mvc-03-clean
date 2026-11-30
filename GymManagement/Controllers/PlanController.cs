using GymManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        // Injected by the DI container (constructor shown in the Part 06 header: PlanController(IPlanRepository planRepository, IMembershipRepository membership...)
        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        [HttpGet] // BaseUrl/Plan/Index
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            return View(plans);
        }
    }
}
