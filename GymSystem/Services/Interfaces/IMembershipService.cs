using GymSystem.ViewModels.Memberships;

namespace GymSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
