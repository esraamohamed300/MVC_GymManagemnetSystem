using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbcontext;
        public SessionRepository(GymDbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Session> query = _dbcontext.Sessions.AsNoTracking()
                                                  .Include(s => s.Trainer);

            if (predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderByDescending(s => s.StartDate).ToListAsync(ct);
        }

        public async Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Sessions.AsNoTracking()
                                            .Include(s => s.Trainer)
                                            .FirstOrDefaultAsync(s => s.Id == id, ct);
        }
    }
}
