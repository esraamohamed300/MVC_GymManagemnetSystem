using MVC.Entities;
using MVC.ViewModel.Memberships;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership> 
    {
        Task<IEnumerable<Membership>> GetAllMembershipWithMemberAndPlanAsync(Expression<Func<Membership, bool>> predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLastestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default);

    }
}
