using AutoMapper;
using MVC.Repositories.Interfaces;
using MVC.ViewModel.Members;
using MVC.Services.Interfaces;
using MVC.Entities;

namespace MVC.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepo;
        private readonly IMembershipRepository _membershipRepo;
        private readonly IMapper _mapper;
        public MemberService(IMemberRepository memberRepository,IMembershipRepository membershiprepo ,IMapper mapper)
        {
            _memberRepo = memberRepository;
            _membershipRepo = membershiprepo;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough =model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now.AddYears(-18));
            if (!isOldEnough)
            {
                return false;
            }

            var isPhoneExists = await _memberRepo.AnyAsync(m => m.Phone == model.Phone, ct);
            if (isPhoneExists)
            {
                return false;
            }
            var isEmailExists = await _memberRepo.AnyAsync(m => m.Email == model.Email, ct);
            if (isEmailExists)
            {
                return false;
            }

            var member = _mapper.Map<Member>(model);
            var result = await _memberRepo.AddAsync(member, ct);

            return result>0;

        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (member is null)
            {
                return false;
            }

            var hasCurrentMembership = await _membershipRepo.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct);
            if (hasCurrentMembership)
            {
                return false;
            }

            return await _memberRepo.DeleteAsync(member, ct) > 0;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _memberRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);  

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithMembershipAsync(id, ct);
            if (member is null)
            {
                return null;
            }
            return _mapper.Map<MemberDetailsViewModel>(member);

        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(m => m.Id==id,false, ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (member is null)
            {
                return false;
            }
            var isPhoneExists = await _memberRepo.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct);
            if (isPhoneExists)
            {
                return false;
            }
            var isEmailExists = await _memberRepo.AnyAsync(m => m.Email == model.Email && m.Id != id, ct);
            if (isEmailExists)
            {
                return false;
            }

            _mapper.Map<UpdateMemberViewModel, Member>(model, member);
            var result = await _memberRepo.UpdateAsync(ct);
            return result > 0;
        }
    }
}
