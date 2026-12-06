using AutoMapper;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Memberships;

namespace GymSystem.Services.Classes
{
    public class MembershipService :IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            //Active Memberships only
            //await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(m => m.EndDate > DateTime.Now, ct: ct);
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct:ct);

            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }
    }
}
