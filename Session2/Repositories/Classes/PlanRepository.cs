using Microsoft.EntityFrameworkCore;
using MVC.Repositories.Interfaces;
using MVC.Contexts;
using MVC.Entities;

namespace MVC.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository 
    {
        private readonly GymDbContext _dbcontext;
        public PlanRepository (GymDbContext dbcontext) : base(dbcontext)
        {
           _dbcontext = dbcontext;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Plans.FindAsync([id],ct);
        }

    }
}
