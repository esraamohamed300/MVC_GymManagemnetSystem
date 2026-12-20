using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC.Services.Interfaces;
using MVC.ViewModel.Sessions;

namespace MVC.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        private async Task PopulateDropDownListAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropdownAsync(ct), "Id", "Name");
        }

   
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _sessionService.GetAllSessionsAsync(ct);
            return View(result);
        }

    
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

 
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateDropDownListAsync(ct);

            var start = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, 0, 0).AddHours(1);
            return View(new CreateSessionViewModel() { StartDate = start, EndDate = start.AddHours(1) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.CreateSessionAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session scheduled successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to schedule session.");
            }
            await PopulateDropDownListAsync(ct);
            return View(model);
        }

  
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var result = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "This session can't be edited.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropDownListAsync(ct);
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.UpdateSessionAsync(id, model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to update this session.");
            }
            await PopulateDropDownListAsync(ct);
            return View(model);
        }

  
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _sessionService.GetSessionToDeleteAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "This session can't be deleted.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "A session that is ongoing can't be deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
