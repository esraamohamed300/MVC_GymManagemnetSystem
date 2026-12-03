using MVC.Entities;
using MVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbcontext;
        public MemberRepository(GymDbContext dbcontext) 
        { 
            _dbcontext = dbcontext;
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbcontext.Members.Add(member);
            return await _dbcontext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
           return await _dbcontext.Members.AnyAsync(predicate, ct);
        }

        public Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
           _dbcontext.Members.Remove(member);
           return _dbcontext.SaveChangesAsync(ct);
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool Tracking = false, CancellationToken ct = default)
        {
            return await (Tracking ?  _dbcontext.Members.FirstOrDefaultAsync(predicate, ct) : _dbcontext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct));

        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct)
        {
            return await _dbcontext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking().Include(m=>m.Memberships
                                                                        .Where(mb => mb.EndDate>DateTime.Now)
                                                                        .OrderByDescending(mb => mb.StartDate)
                                                                        .Take(1))
                                                            .ThenInclude(mb => mb.Plan)
                                                            .FirstOrDefaultAsync(mb=> mb.Id == id,ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _dbcontext.SaveChangesAsync(ct);
        }
    }
}
