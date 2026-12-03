using MVC.ViewModel.Plans;

namespace MVC.Services.Interfaces
{
    public interface IPlanService
    {
        Task <IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task <UpdatePlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id,UpdatePlanViewModel updatedPlan, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
