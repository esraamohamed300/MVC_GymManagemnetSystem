using AutoMapper;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModel.Trainers;

namespace MVC.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;
        public TrainerService(ITrainerRepository trainerRepo, IMapper mapper)
        {
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null)
            {
                return null;
            }
            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now.AddYears(-18));
            if (!isOldEnough)
            {
                return false;
            }

            var isPhoneExists = await _trainerRepo.AnyAsync(t => t.Phone == model.Phone, ct);
            if (isPhoneExists)
            {
                return false;
            }

            var isEmailExists = await _trainerRepo.AnyAsync(t => t.Email == model.Email, ct);
            if (isEmailExists)
            {
                return false;
            }

            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.Now;

            var result = await _trainerRepo.AddAsync(trainer, ct);
            return result > 0;
        }

        public async Task<TrainerUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null)
            {
                return null;
            }
            return _mapper.Map<TrainerUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null)
            {
                return false;
            }
            var isPhoneExists = await _trainerRepo.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct);
            if (isPhoneExists)
            {
                return false;
            }

            var isEmailExists = await _trainerRepo.AnyAsync(t => t.Email == model.Email && t.Id != id, ct);
            if (isEmailExists)
            {
                return false;
            }

            _mapper.Map<TrainerUpdateViewModel, Trainer>(model, trainer);
            trainer.UpdatedAt = DateTime.Now;

            var result = await _trainerRepo.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null)
            {
                return false;
            }

            var hasSessions = await _trainerRepo.HasSessionsAsync(id, ct);
            if (hasSessions)
            {
                return false;
            }

            var result = await _trainerRepo.DeleteAsync(trainer, ct);
            return result > 0;
        }
    }
}
