using MVC.Entities;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression <Func<Membership,bool>> predicate, CancellationToken ct);
    }
}
