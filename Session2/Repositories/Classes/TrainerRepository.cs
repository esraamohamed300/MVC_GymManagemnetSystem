using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbcontext;
        public TrainerRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Trainers.FindAsync([id], ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbcontext.Trainers.AnyAsync(predicate, ct);
        }

        public async Task<bool> HasSessionsAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Sessions.AnyAsync(s => s.TrainerId == id, ct);
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        { 
            _dbcontext.Trainers.Add(trainer);
            return await _dbcontext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {

            _dbcontext.Trainers.Remove(trainer);
            return await _dbcontext.SaveChangesAsync(ct);
        }
    }
}
