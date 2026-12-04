using MVC.Services.Interfaces;
using MVC.ViewModel.Memberships;
using MVC.Repositories.Interfaces;
using AutoMapper;
namespace MVC.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepo;
        private readonly IMapper _mapper;
        public MembershipService(IMembershipRepository membershipRepo , IMapper mapper)
        {
            _membershipRepo = membershipRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepo.GetAllMembershipWithMemberAndPlanAsync(ct:ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }
    }
}
