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
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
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
            var members = await _membershipService.GetMembersWithoutMembershipAsync(ct);
            var plans = await _membershipService.GetActivePlansAsync(ct);

            ViewBag.Members = new SelectList(members, nameof(MemberSelectListViewModel.Id), nameof(MemberSelectListViewModel.Name));
            ViewBag.Plans = new SelectList(plans, nameof(PlanSelectListViewModel.Id), nameof(PlanSelectListViewModel.Name));
        }
    }
}
