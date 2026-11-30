using GymManagement.Contexts;
using GymManagement.Repositories.Classes;
using GymManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanRepository planRepository = new PlanRepository();

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepository.GetAllAsync(ct);
            return View(plans);
        }
    }
}
