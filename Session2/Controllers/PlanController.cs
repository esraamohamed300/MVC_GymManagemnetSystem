using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using MVC.Repositories.Classes;
using MVC.Services.Interfaces;
using MVC.ViewModel.Plans;
namespace MVC.Controllers
{
    public class PlanController : Controller
    { 
        private readonly IPlanService _planService;
        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var Result = await _planService.GetPlanToUpdateAsync(id, ct);
             
            if (Result is null)
            {
                TempData["ErrorMessage"] = "This plan can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }
            
            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);

            if (!result)
            {
                ModelState.AddModelError("", "Failed to update this plan");
                return View(UpdatedPlan);
            }

            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
               
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            if (!ModelState.IsValid) {
                return RedirectToAction(nameof(Index));
            }
            var result = await _planService.ToggleActivationAsync(id,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status changed successfully.";
               
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to change the status of this plan.";
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
