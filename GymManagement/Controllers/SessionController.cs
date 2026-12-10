using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Sessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await FillTrainersAsync(ct);
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await FillTrainersAsync(ct);
                return View(createSession);
            }

            var error = await _sessionService.CreateSessionAsync(createSession, ct);

            if (error is not null)
            {
                ModelState.AddModelError(string.Empty, error);
                await FillTrainersAsync(ct);
                return View(createSession);
            }

            TempData["SuccessMessage"] = "Session Scheduled Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be edited";
                return RedirectToAction(nameof(Index));
            }

            await FillTrainersAsync(ct);
            return View(session);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await FillTrainersAsync(ct);
                return View(updateSession);
            }

            var error = await _sessionService.UpdateSessionAsync(id, updateSession, ct);

            if (error is not null)
            {
                ModelState.AddModelError(string.Empty, error);
                await FillTrainersAsync(ct);
                return View(updateSession);
            }

            TempData["SuccessMessage"] = "Session Updated Successfully";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionToDeleteAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "This session can't be deleted";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Delete Session";

            return RedirectToAction(nameof(Index));
        }

        private async Task FillTrainersAsync(CancellationToken ct)
        {
            var trainers = await _sessionService.GetTrainersAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, nameof(TrainerSelectListViewModel.Id), nameof(TrainerSelectListViewModel.Name));
        }
    }
}
