using Microsoft.EntityFrameworkCore;
using MVC.Repositories.Interfaces;
using MVC.Contexts;
using MVC.Entities;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository 
    { 
        private readonly GymDbContext _dbcontext;
        public MembershipRepository  (GymDbContext dbcontext) : base(dbcontext)
        {
           _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipWithMemberAndPlanAsync(Expression<Func<Membership, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbcontext.Memberships.AsNoTracking()
                                                .Include(m => m.Member)
                                                .Include(m => m.Plan);
                 

            if (predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLastestEndDateAsync(int memberId,DateTime dateTime, CancellationToken ct = default)
        {
            return await _dbcontext.Memberships.AsNoTracking()
                .Where(m => m.MemberId == memberId && m.EndDate > dateTime )
                .Select(m => m.EndDate)
                .MaxAsync(endDate => (DateTime?)endDate, ct);
        }
    }
}
