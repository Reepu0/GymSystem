using AutoMapper;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Members;
namespace GymSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        
        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            var viewModel = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return viewModel;
        }

        public async Task<MemberDetailViewModel?> GetMemberDetails(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);

            if (member is null)
                return null;

            var viewModel = _mapper.Map<MemberDetailViewModel>(member);

            var membership = member.MemberShips.FirstOrDefault();

            if (membership is not null)
                viewModel.MembershipStatus = membership.Status;

            return viewModel;
        }
    }
}
