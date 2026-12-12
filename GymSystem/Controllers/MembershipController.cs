using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystem.Controllers
{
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

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct = default)
        {
            await PopulateDropDownsAsync(ct);
            return View(new CreateMembershipViewModel() {MemberId = memberId ?? 0, StartDate = DateTime.Today});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownsAsync(ct);
                return View(model);

            }
            var result = await _membershipService.CreateMembershipAsync(model,ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Membership Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Cannot Create this Membership");
                await PopulateDropDownsAsync(ct);
                return View(model);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberid, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(memberid, ct);

            if (result)
                TempData["SuccessMessage"] = "Membership cancelled.";
            else
                TempData["ErrorMessage"] = "Cannot Cancel this Membership";

             
            return RedirectToAction(nameof(Index));
        }








        private async Task PopulateDropDownsAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");

        }
    }
}
