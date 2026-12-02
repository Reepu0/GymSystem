using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Plans;

namespace GymSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync();

            return plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                isActive = p.isActive,
                Name = p.Name,
                Price = p.Price
            }).OrderBy(p => p.DurationDays);
        }

        public async Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);

            if (plan is null || !plan.isActive)
                return null;

            if (await _membershipRepository.AnyAsync(m => m.Id == planId && m.EndDate > DateTime.Now, ct))
                return null;

            return new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

        }


        public async Task<bool> UpdatePlanAsync(int planId, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId);

            if (plan is null || !plan.isActive)
                return false;

            if (await _membershipRepository.AnyAsync(m => m.Id == planId && m.EndDate > DateTime.Now, ct))
                return false;

            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0 ;

        }




        public async Task<bool> ToggleActivation(int planId, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);

            if (plan is null || await _membershipRepository.AnyAsync(m => m.Id == planId && m.EndDate > DateTime.Now, ct))
                return false;

            plan.isActive = !plan.isActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
    }
}
