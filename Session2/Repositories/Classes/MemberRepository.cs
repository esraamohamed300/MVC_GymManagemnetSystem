using MVC.Entities;
using MVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbcontext;
        public MemberRepository(GymDbContext dbcontext) : base(dbcontext)
        { 
            _dbcontext = dbcontext;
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

        public async Task<string?> GetPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking()
                                       .Where(m => m.Id == id)
                                       .Select(m => m.Photo)
                                       .FirstOrDefaultAsync(ct);
        }
    }
}
