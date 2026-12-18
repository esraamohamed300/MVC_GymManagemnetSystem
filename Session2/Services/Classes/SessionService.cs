using AutoMapper;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModel.Sessions;

namespace MVC.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepo;
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepo, ITrainerRepository trainerRepo, IMapper mapper)
        {
            _sessionRepo = sessionRepo;
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepo.GetAllSessionsWithTrainerAsync(ct: ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(id, ct);
            if (session is null)
            {
                return null;
            }
            return _mapper.Map<SessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropdownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (!(model.StartDate > DateTime.Now && model.EndDate > model.StartDate))
            {
                return false;
            }

            var isTrainerExists = await _trainerRepo.AnyAsync(t => t.Id == model.TrainerId, ct);
            if (!isTrainerExists)
            {
                return false;
            }

            var isTrainerBusy = await IsTrainerBusyAsync(model.TrainerId, model.StartDate, model.EndDate, null, ct);
            if (isTrainerBusy)
            {
                return false;
            }

            var session = _mapper.Map<Session>(model);
            var result = await _sessionRepo.AddAsync(session, ct);
            return result > 0;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
        
            var session = await _sessionRepo.FirstOrDefaultAsync(s => s.Id == id && s.StartDate > DateTime.Now, false, ct);
            if (session is null)
            {
                return null;
            }
            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(s => s.Id == id && s.StartDate > DateTime.Now, true, ct);
            if (session is null)
            {
                return false;
            }

            if (!(model.StartDate > DateTime.Now && model.EndDate > model.StartDate))
            {
                return false;
            }

            var isTrainerExists = await _trainerRepo.AnyAsync(t => t.Id == model.TrainerId, ct);
            if (!isTrainerExists)
            {
                return false;
            }

            var isTrainerBusy = await IsTrainerBusyAsync(model.TrainerId, model.StartDate, model.EndDate, id, ct);
            if (isTrainerBusy)
            {
                return false;
            }

            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;

            var result = await _sessionRepo.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<SessionViewModel?> GetSessionToDeleteAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(id, ct);
            if (session is null || (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now))
            {
                return null;
            }
            return _mapper.Map<SessionViewModel>(session);
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(s => s.Id == id , true, ct);
            if (session is null || (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now))
            {
                return false;
            }

            var result = await _sessionRepo.DeleteAsync(session, ct);
            return result > 0;
        }

        private async Task<bool> IsTrainerBusyAsync(int trainerId, DateTime startDate, DateTime endDate, int? ignoreSessionId, CancellationToken ct)
        {
            return await _sessionRepo.AnyAsync(s => s.TrainerId == trainerId
                                                 && s.Id != ignoreSessionId
                                                 && s.StartDate < endDate
                                                 && s.EndDate > startDate, ct);
        }
    }
}
