using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        [HttpGet] // BaseUrl/Plan/Index
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                // TODO: Show Error Message
                return RedirectToAction(nameof(Index));
            }
            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct); // tail of lambda cut off in frame; condition guessed
            if (flag)
            {
                // TODO: Show Error Message
                return RedirectToAction(nameof(Index));
            }
            return View(plan); // Part 06: view gets the Plan entity (EditPlanViewModel only arrives in Part 08)
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Plan plan, CancellationToken ct = default)
        {
            var planFromDb = await _planRepository.GetByIdAsync(plan.Id, ct);

            if (planFromDb is null || !planFromDb.IsActive)
            {
                // TODO: Show Error Message
                return RedirectToAction(nameof(Index));
            }
            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == plan.Id && M.EndDate > DateTime.Now, ct); // tail cut off in frame
            if (flag)
            {
                // TODO: Show Error Message
                return RedirectToAction(nameof(Index));
            }

            // Apply Update
            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdatedAt = DateTime.Now;

            // Save Changes
            var result = await _planRepository.UpdateAsync(ct);
            if (result > 0)
            {
                // Success Message
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Failed To Edit Plan !");
            return View(plan);
        }
    }
}
