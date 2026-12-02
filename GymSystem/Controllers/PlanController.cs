using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Classes;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }


        public async Task<IActionResult> Index()
        {
            var planViewModels = await _planService.GetAllPlansAsync();

            return View(planViewModels);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanViewModelAsync(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "This Plan Can't be edited";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(UpdatedPlan);

            var result = await _planService.UpdatePlanAsync(id,UpdatedPlan,ct);

            if(!result)
            {
                TempData["ErrorMessage"] = "Plan Failed to update";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivation(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to change plan status";
                return RedirectToAction(nameof(Index));
        }
    }
}
