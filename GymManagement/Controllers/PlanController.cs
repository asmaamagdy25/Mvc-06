using GymManagement.Services.Interfaces;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planViewModels = await _planService.GetAllPlansAsync(ct);
            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var viewModel = await _planService.GetPlanToUpdateAsync(id, ct);

            if (viewModel is null)
            {
                TempData["ErrorMessage"] = "This Plan Can't Be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updatedPlan);

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = "Failed To Update Plan";
            ModelState.AddModelError(string.Empty, "Failed To Edit Plan !");
            return View(updatedPlan);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await _planService.ToggleActivatonAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Change Plan Status";

            return RedirectToAction("Index");
        }
    }
}
