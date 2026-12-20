using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModel;
using MVC.Entities;
namespace MVC.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepo;
        private readonly IGenericRepository<Trainer> _trainerRepo;
        private readonly IGenericRepository<Plan> _planRepo;
        private readonly IGenericRepository<Session> _sessionRepo;
        public AnalyticsService(IGenericRepository<Member> memberRepo, IGenericRepository<Trainer> trainerRepo, IGenericRepository<Plan> planRepo , IGenericRepository<Session> sessionRepo)
        {
            _memberRepo = memberRepo;
            _trainerRepo = trainerRepo;
            _planRepo = planRepo;
            _sessionRepo = sessionRepo;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            return new AnalyticsViewModel()
            {
                TotalMembers = await _memberRepo.CountAsync(ct: ct),
                ActiveMembers = await _memberRepo.CountAsync(m => m.Memberships.Any(mb=>mb.StartDate<DateTime.Now && mb.EndDate>DateTime.Now), ct),
                TotalTrainers = await _trainerRepo.CountAsync(ct: ct),
                ActivePlans = (await _planRepo.GetAllAsync(p=>p.IsActive,ct)).Count(),
                UpcomingSessions = await _sessionRepo.CountAsync(s => s.StartDate > DateTime.Now, ct),
                OngoingSessions = await _sessionRepo.CountAsync(s => s.StartDate < DateTime.Now && s.EndDate > DateTime.Now, ct),
                CompletedSessions = await _sessionRepo.CountAsync(s => s.EndDate < DateTime.Now, ct)
            };
        }
    }
}
