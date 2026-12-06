using GymSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public IActionResult Index(CancellationToken ct)
        {
            var memberships = _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }
    }
}
