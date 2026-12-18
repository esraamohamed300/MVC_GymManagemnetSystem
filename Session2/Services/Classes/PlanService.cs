using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.Repositories.Classes;
using MVC.ViewModel.Plans;
namespace MVC.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepo;
        private readonly IMembershipRepository _membershipRepo;
        public PlanService(IPlanRepository planRepo, IMembershipRepository membershipRepo)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct )
        {
            var plans = await _planRepo.GetAllAsync(ct: ct);
            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive

            });
            return plansViewModel;
        }

        public async Task<UpdatePlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
            {
               return null;
            }
            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                return null;
            }
            var viewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,

            };
            return viewModel;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {

            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
            {
                return false;
            }

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == plan.Id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                return false;
            }

            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Price = updatedPlan.Price;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepo.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                return false;
            }
            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == plan.Id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships && plan.IsActive)
            {
                return false;
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepo.UpdateAsync(ct) > 0;

        }
    }
}
