using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        } 
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetails(id,ct);

            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if(!ModelState.IsValid) return View(model);
            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Member with this email or phonenumber exists already or is not old enough");
                return View(model);
            }


            TempData["SuccessMessage"] = "Member Created Successfully";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int Id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(Id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int Id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _memberService.UpdateMemberDetailsAsync(Id, model, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No Changes were made");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Updated Successfully";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct) 
        {
            var member = await _memberService.GetMemberDetails(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Member Deleted Successfully ";
            else
                TempData["ErrorMessage"] = "Member Cannot be Deleted";

            return RedirectToAction(nameof(Index));

        }


        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);

            if (photo is null) return NotFound();

            var file = _attachmentService.GetFile(photo, "MembersPictures");

            if (file is null) return NotFound();

            return File(file.Value.stream, file.Value.ContentType);

        }

    }
}
