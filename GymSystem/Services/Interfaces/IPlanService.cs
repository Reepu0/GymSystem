using GymSystem.ViewModels.Plans;

namespace GymSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int planId, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int planId, UpdatePlanViewModel model, CancellationToken ct = default);

        Task<bool> ToggleActivation(int planId, CancellationToken ct);
    }
}
