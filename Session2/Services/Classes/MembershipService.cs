using MVC.Services.Interfaces;
using MVC.ViewModel.Memberships;
using MVC.Repositories.Interfaces;
using MVC.Entities;
using AutoMapper;
namespace MVC.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepo;
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepo;
        private readonly IPlanRepository _planRepo;
        public MembershipService(IMembershipRepository membershipRepo
                                , IMapper mapper
                                , IMemberRepository memberRepo,
                                IPlanRepository planRepo)   
        {
            _membershipRepo = membershipRepo;
            _mapper = mapper;
            _memberRepo = memberRepo;
            _planRepo = planRepo;
        }

        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var membership = await _membershipRepo.FirstOrDefaultAsync(m=>m.Id == id && m.EndDate > DateTime.Now, true,ct);
            if(membership is null)
            {
                return false;
            }
            if (membership.StartDate > DateTime.Now)
            {
                return await _membershipRepo.DeleteAsync(membership, ct) > 0;
            }
            else { 
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await _membershipRepo.UpdateAsync(ct) > 0;
            }

        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var isMemberExists = await _memberRepo.AnyAsync(m => m.Id == model.MemberId, ct);
            if(!isMemberExists)
            {
                return false;
            }

            var plan = await _planRepo.GetByIdAsync(model.PlanId, ct);
            if(plan is null || !plan.IsActive)
            {
                return false;
            }
            var startDate = model.StartDate ?? DateTime.Now;
            if (startDate < DateTime.Now.Date)
            {
                return false;
            }
            var lastestEndDate = await _membershipRepo.GetLastestEndDateAsync(model.MemberId, DateTime.Now, ct);
            if(lastestEndDate.HasValue && startDate < lastestEndDate.Value)
            {
                startDate = lastestEndDate.Value;
            }

            var membership = new Membership()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays),
                CreatedAt = DateTime.Now
            };

           return await _membershipRepo.AddAsync(membership, ct) > 0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepo.GetAllMembershipWithMemberAndPlanAsync(ct:ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectViewModel>> GetMembersForDropdownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct:ct);
            return _mapper.Map<IEnumerable<MemberSelectViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectViewModel>> GetPlansForDropdownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(P =>P.IsActive,ct);
            return _mapper.Map<IEnumerable<PlanSelectViewModel>>(plans);    
        }
    }
}
