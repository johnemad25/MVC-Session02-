using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {

        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlansController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }



        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            var planViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });

            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if(plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (flag)
            {
                return RedirectToAction(nameof(Index));

            }

            var planViewModel = new EditPlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(planViewModel);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan, CancellationToken ct = default)
        {

            if (!ModelState.IsValid) return View(plan);

            var planFromDb = await _planRepository.GetByIdAsync(id, ct);

            if (planFromDb is null || !planFromDb.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (flag)
            {
                return RedirectToAction(nameof(Index));

            }

            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct);
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));

            }

            ModelState.AddModelError(string.Empty, "Failed To Edit Plan !");
            return View(plan);


        }

    }
}
