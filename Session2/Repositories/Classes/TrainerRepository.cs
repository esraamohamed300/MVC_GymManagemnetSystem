using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDbContext _dbcontext;
        public TrainerRepository(GymDbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Trainers.FindAsync([id], ct);
        }

        public async Task<bool> HasSessionsAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Sessions.AnyAsync(s => s.TrainerId == id, ct);
        }

    }
}
