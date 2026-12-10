using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class MemberController : Controller
    {
        private const string MembersFolder = "MembersPictures";

        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }

        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct = default)
        {
            var photoName = await _memberService.GetMemberPhotoNameAsync(id, ct);
            if (string.IsNullOrWhiteSpace(photoName)) return NotFound();

            var file = _attachmentService.GetFile(photoName, MembersFolder);
            if (file is null) return NotFound();

            return File(file.Value.Stream, file.Value.ContentType);
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }

            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createMember);

            var result = await _memberService.CreateMemberAsync(createMember, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email Or Phone already exists");
                return View(createMember);
            }

            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }

            return View(member);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateMember);

            var result = await _memberService.UpdateMemberAsync(id, updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member");
                return View(updateMember);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction("Details", new { id = id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }

            return View(memberViewModel);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete member. Cancel the membership first.";
                return RedirectToAction("Index");
            }

            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}
