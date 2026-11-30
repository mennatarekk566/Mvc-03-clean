using GymManagement.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private GymDbContext dbContext = new();

        public IActionResult IndexTest()
        {
            return View(); // Just To Go For Explaining Razor Views
        }

        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync(); // queryable vs enumerable
            return View(plans);
        }
    }
}
