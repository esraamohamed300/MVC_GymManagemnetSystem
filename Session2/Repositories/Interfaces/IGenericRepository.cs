using MVC.Entities;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
        Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate=null, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(T entity, CancellationToken ct = default);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool Tracking = false, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(T entity, CancellationToken ct = default);

    }
}
