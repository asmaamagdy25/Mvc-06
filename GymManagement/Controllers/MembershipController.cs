using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await _membershipService.GetAllMembershipsWithPLanAndMemberAsync(ct);
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await FillListsAsync(ct);
            return View();
        }

        private async Task FillListsAsync(CancellationToken ct)
        {
            var members = await _membershipService.GetMembersForDropDownAsync(ct);
            var plans = await _membershipService.GetPlansForDropDownAsync(ct);

            ViewBag.Members = new SelectList(members, nameof(MemberSelectListViewModel.Id), nameof(MemberSelectListViewModel.Name));
            ViewBag.Plans = new SelectList(plans, nameof(PlanSelectListViewModel.Id), nameof(PlanSelectListViewModel.Name));
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await FillListsAsync(ct);
                return View(createMembership);
            }

            var result = await _membershipService.CreateMembershipAsync(createMembership, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "This member already has an active or upcoming membership, or the plan is not available.");
                await FillListsAsync(ct);
                return View(createMembership);
            }

            TempData["SuccessMessage"] = "Membership Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Membership Cancelled";
            else
                TempData["ErrorMessage"] = "Failed To Cancel Membership";

            return RedirectToAction(nameof(Index));
        }
    }
}
