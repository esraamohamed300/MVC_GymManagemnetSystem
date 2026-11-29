using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using MVC.Repositories.Classes;
using MVC.ViewModel;

namespace MVC.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepo;
        private readonly IMembershipRepository _membershipRepo;
        public PlanController(IPlanRepository planRepo, IMembershipRepository membershipRepo)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(ct);
            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive

            });
            return View(plansViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can't be edited.";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                TempData["ErrorMessage"] = "This plan can't be edited.";

                return RedirectToAction(nameof(Index));
            }
            var viewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,

            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }
               

            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == plan.Id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                TempData["ErrorMessage"] = "This plan can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Price = UpdatedPlan.Price;
            plan.UpdatedAt = DateTime.Now;

            var result= await _planRepo.UpdateAsync(ct);
            if (result>0)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty , "Failed to update plan");
                return View(UpdatedPlan);
            }
               
        }

    }
}
