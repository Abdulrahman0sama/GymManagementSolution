using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.TrainerViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TrainerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            if (!trainers.Any()) return [];

            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, false, ct);
            if (trainer is null) return null;

            return _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<Result> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var emailExists = await trainerRepo.AnyAsync(t => t.Email == model.Email, ct);
            if (emailExists) return Result.Validation("Email already exists");

            var phoneExists = await trainerRepo.AnyAsync(t => t.Phone == model.Phone, ct);
            if (phoneExists) return Result.Validation("Phone number already exists");

            var trainer = _mapper.Map<Trainer>(model);
            trainerRepo.Add(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to create trainer");
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, false, ct);
            if (trainer is null) return null;

            return _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<Result> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var trainer = await trainerRepo.GetByIdAsync(id, true, ct);
            if (trainer is null) return Result.NotFound("Trainer not found");

            var emailExists = await trainerRepo.AnyAsync(t => t.Id != id && t.Email == model.Email, ct);
            if (emailExists) return Result.Validation("Email already exists");

            var phoneExists = await trainerRepo.AnyAsync(t => t.Id != id && t.Phone == model.Phone, ct);
            if (phoneExists) return Result.Validation("Phone number already exists");

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;

            trainerRepo.Update(trainer);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to update trainer");
        }

        public async Task<Result> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var trainer = await trainerRepo.GetByIdAsync(id, true, ct);
            if (trainer is null) return Result.NotFound("Trainer not found");

            var hasActiveOrUpcomingSessions = await _unitOfWork.GetRepository<Session>()
                .AnyAsync(s => s.TrainerId == id && s.EndDate > DateTime.Now, ct);
            if (hasActiveOrUpcomingSessions)
                return Result.Fail("Cannot delete trainer assigned to upcoming or ongoing sessions");

            trainerRepo.Delete(trainer);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to delete trainer");
        }
    }
}
