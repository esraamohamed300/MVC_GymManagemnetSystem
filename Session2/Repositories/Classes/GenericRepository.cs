using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;
namespace MVC.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly GymDbContext _dbcontext;
        public GenericRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<int> AddAsync(T entity, CancellationToken ct = default)
        {
            _dbcontext.Set<T>().Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbcontext.Set<T>().AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(T entity, CancellationToken ct = default)
        {
            _dbcontext.Set<T>().Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool Tracking = false, CancellationToken ct = default)
        {
            return await (Tracking ? _dbcontext.Set<T>().FirstOrDefaultAsync(predicate, ct) : _dbcontext.Set<T>().AsNoTracking().FirstOrDefaultAsync(predicate, ct));

        }
        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Set<T>().FindAsync([id], ct);
        }
        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
        {
            if (predicate is not null)
            {
                return await _dbcontext.Set<T>().AsNoTracking().Where(predicate).ToListAsync(ct);

            }
            else
            {
                return await _dbcontext.Set<T>().AsNoTracking().ToListAsync(ct);
            }
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);
            }

            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
        {
           if (predicate is not null)
            {
                return await _dbcontext.Set<T>().CountAsync(predicate, ct);
            }
            else
            {
                return await _dbcontext.Set<T>().CountAsync(ct);
            }
        }
    }
}
