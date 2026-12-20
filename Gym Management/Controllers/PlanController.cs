using Gym_Management.Entities;
using Gym_Management.Repositories.Interfaces;
using Gym_Management.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository,
                              IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index(CancellationToken CT = default)
        {
            var plans = await _planRepository.GetAllPlansAsync(CT);
            var planViewModels = plans.Select(p => new PlanViewModel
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

        public async Task<IActionResult> Edit(int id, CancellationToken CT = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, CT);
            var hasCurrentMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, CT);
            if (plan is null || !plan.IsActive)
            {
                TempData.Remove("SuccessMessage");
                TempData["ErrorMessage"] = "Plan not found or inactive";
                return RedirectToAction(nameof(Index));
            }
            if(hasCurrentMemberships)
            {
                TempData.Remove("SuccessMessage");
                TempData["ErrorMessage"] = "Cannot edit plan with current memberships.";
                return RedirectToAction(nameof(Index));
            }
            var updatedPlanViewModel = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(updatedPlanViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdatePlanViewModel UpdatedPlan, CancellationToken CT = default)
        {
            if(!ModelState.IsValid)
            {
                foreach (var e in ModelState.Where(x => x.Value!.Errors.Count > 0))
                    Console.WriteLine($"{e.Key}: {string.Join(", ", e.Value!.Errors.Select(x => x.ErrorMessage))}");

                return View(UpdatedPlan);
            }

            var plan = await _planRepository.GetPlanByIdAsync(id, CT);
            var hasCurrentMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, CT);
            if (plan is null || !plan.IsActive)
            {
                TempData.Remove("SuccessMessage");
                TempData["ErrorMessage"] = "Plan not found or inactive";
                return RedirectToAction(nameof(Index));
            }
            if (hasCurrentMemberships)
            {
                TempData.Remove("SuccessMessage");
                TempData["ErrorMessage"] = "Cannot edit plan with current memberships.";
                return RedirectToAction(nameof(Index));
            }
            
            plan.Price = UpdatedPlan.Price;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Description = UpdatedPlan.Description;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(CT);
            if(result > 0)
            {
                TempData.Remove("ErrorMessage");
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update plan.");
                return View(UpdatedPlan);
            }
        }
    }
}
