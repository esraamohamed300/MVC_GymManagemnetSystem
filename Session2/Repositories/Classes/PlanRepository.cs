using Microsoft.EntityFrameworkCore;
using MVC.Repositories.Interfaces;
using MVC.Contexts;
using MVC.Entities;

namespace MVC.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbcontext;
        public PlanRepository (GymDbContext dbcontext)
        {
           _dbcontext = dbcontext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Plans.FindAsync([id],ct);
        }

        public async Task<int> UpdateAsync( CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);
            }
            catch (Exception ex) {
                Console.WriteLine(ex);
                return 0;
            
            }

        }
    }
}
