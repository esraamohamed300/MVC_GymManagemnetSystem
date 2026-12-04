using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Entities;
namespace MVC.Repositories.Interfaces
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        Task<Plan?> GetByIdAsync(int id ,CancellationToken ct = default);

    }
}
