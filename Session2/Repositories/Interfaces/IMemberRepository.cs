using MVC.Entities;
using System.Linq.Expressions;
namespace MVC.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task <int> AddAsync(Member member, CancellationToken ct = default);
        Task <Member?>FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate,bool Tracking = false, CancellationToken ct = default);
        Task <int> UpdateAsync( CancellationToken ct = default);
        Task <int> DeleteAsync(Member member, CancellationToken ct = default);
    }
}
