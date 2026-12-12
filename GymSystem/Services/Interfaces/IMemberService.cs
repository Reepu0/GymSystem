using GymSystem.ViewModels.Members;

namespace GymSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailViewModel?> GetMemberDetails(int memberId, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);

        Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default);

        Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default);
    }
}
