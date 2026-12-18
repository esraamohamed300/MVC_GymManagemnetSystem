using MVC.ViewModel.Memberships;
namespace MVC.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectViewModel>> GetPlansForDropdownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectViewModel>> GetMembersForDropdownAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default);

    }
}
