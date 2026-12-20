using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC.Services.Interfaces;
using MVC.ViewModel.Memberships;

namespace MVC.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;
        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        private async Task PopulateDropDownListAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropdownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropdownAsync(ct), "Id", "Name");
        }

        public async Task<IActionResult> Create(int id, CancellationToken ct)
        {
            await PopulateDropDownListAsync(ct); 
            return View(new CreateMembershipViewModel() { Id = id, StartDate = DateTime.Now });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _membershipService.CreateMembershipAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to create membership");    
            }
            await PopulateDropDownListAsync(ct);
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership canceled successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
