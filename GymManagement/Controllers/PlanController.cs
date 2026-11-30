using GymManagement.Contexts;
using GymManagement.Repositories.Classes;
using GymManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        // Depend on the abstraction (slide: "Why Depend on an Interface").
        // IPlanRepository planRepository = new PlanRepository();       // today
        // IPlanRepository planRepository = new CachedPlanRepository(); // tomorrow
        private readonly IPlanRepository planRepository = new PlanRepository();
        // private readonly IPlanRepository planRepository = new TestPlanRepository(); // swapped briefly in the video

        [HttpGet] // BaseUrl/Plan/Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepository.GetAllAsync(ct);
            return View(plans);
        }
    }
}
