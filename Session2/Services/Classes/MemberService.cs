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
        private readonly IAttachmentService _attachmentService;
        private const string PhotosFolder = "MembersPictures";
        public MemberService(IMemberRepository memberRepository,IMembershipRepository membershiprepo ,IMapper mapper, IAttachmentService attachmentService)
        {
            _memberRepo = memberRepository;
            _membershipRepo = membershiprepo;
            _attachmentService = attachmentService;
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

            await using var photoStream = model.PhotoFile?.OpenReadStream();
            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile?.FileName, PhotosFolder, ct);
            if (string.IsNullOrEmpty(photo)) { 
                return false;
            }
            var member = _mapper.Map<Member>(model);
            member.Photo = photo;
            var result = await _memberRepo.AddAsync(member, ct);
            if (result == 0)
            {
                 _attachmentService.Delete(photo, PhotosFolder);
            }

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

            var result = await _memberRepo.DeleteAsync(member, ct) > 0;
            if (result)
            {
                _attachmentService.Delete(member.Photo, PhotosFolder);
            }

            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _memberRepo.GetAllAsync(ct: ct);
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

            string? oldPhoto = null;
            string? newPhoto = null;

            if (model.PhotoFile is not null)
            {
                await using var photoStream = model.PhotoFile.OpenReadStream();
                newPhoto = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, ct);
                if (string.IsNullOrEmpty(newPhoto))
                {
                    return false;   
                }
                oldPhoto = member.Photo;
                member.Photo = newPhoto;
            }
            _mapper.Map<UpdateMemberViewModel, Member>(model, member);

            var result = await _memberRepo.UpdateAsync(ct);

            if (result > 0)
            {
                if (!string.IsNullOrEmpty(oldPhoto))
                {
                    _attachmentService.Delete(oldPhoto, PhotosFolder);
                }
            }
            else if (!string.IsNullOrEmpty(newPhoto))
            {
                _attachmentService.Delete(newPhoto, PhotosFolder); 
            }
            return result > 0;
        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _memberRepo.GetPhotoAsync(id, ct);
        }
    }
}
