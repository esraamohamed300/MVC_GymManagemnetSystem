using MVC.Entities;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default);
    }
}
