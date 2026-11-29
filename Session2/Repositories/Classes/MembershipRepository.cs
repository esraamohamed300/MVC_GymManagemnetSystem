using Microsoft.EntityFrameworkCore;
using MVC.Repositories.Interfaces;
using MVC.Contexts;
using MVC.Entities;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    { 
        private readonly GymDbContext _dbcontext;
        public MembershipRepository  (GymDbContext dbcontext)
        {
           _dbcontext = dbcontext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct)
        {
            return await _dbcontext.Memberships.AnyAsync(predicate, ct);
        }
    }
}
