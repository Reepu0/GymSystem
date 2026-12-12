using AutoMapper;
using AutoMapper.Execution;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Members;
namespace GymSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;
        private const string PhotosFolder = "MembersPictures";

        public MemberService(IMemberRepository memberRepository,IMapper mapper, IMembershipRepository membershipRepository, IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);

            if (!isOldEnough)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone))
                return false;




            await using var photoStream = model.PhotoFile.OpenReadStream();

            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, ct);

            if (string.IsNullOrEmpty(photo))
                return false;



            var member = _mapper.Map<Entities.Member>(model);
            member.Photo = photo;

            var result = await _memberRepository.AddAsync(member, ct) > 0;
            return result;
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

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, ct:ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, tracking: true, ct: ct);

            if (member is null) return false;

            var now = DateTime.Now;
            
            if (await _membershipRepository.AnyAsync(m => m.MemberId == id && m.EndDate > now))
                return false;

            var result = await _memberRepository.DeleteAsync(member, ct) > 0;

            if(result && member.Photo is not null)
            {
                _attachmentService.Delete(member.Photo, PhotosFolder);
            }

            return result;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id,tracking:true, ct:ct);

            if (member is null) return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct))
                return false;

            _mapper.Map(model,member);

            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        public Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            return _memberRepository.GetPhotoAsync(id, ct);
        }
    }
}
 