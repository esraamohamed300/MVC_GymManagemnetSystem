using MVC.Entities;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default);
    }
}
