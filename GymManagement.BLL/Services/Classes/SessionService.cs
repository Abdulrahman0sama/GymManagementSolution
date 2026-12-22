using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.SessionViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Data.Models.Enums;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionAsync(CancellationToken ct = default)
        {
            var sessions = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(ct: ct);
            if (!sessions.Any()) return null;

            var mappedSessions = _mapper.Map<IEnumerable<SessionViewModel>>(sessions).ToList();
            foreach (var session in mappedSessions)
            {
                var bookedSlots = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
                session.AvailableSlots = session.Capacity - bookedSlots;
            }
            return mappedSessions;
        }

        public async Task<Result<SessionViewModel>> GetSessionByIdAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategoryByIdAsync(id, ct);
            if (session is null) return Result<SessionViewModel>.NotFound("Session not found");

            var mappedSession = _mapper.Map<SessionViewModel>(session);
            var bookedSlots = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(id, ct);
            mappedSession.AvailableSlots = mappedSession.Capacity - bookedSlots;

            return Result<SessionViewModel>.Ok(mappedSession);
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate) return Result.Validation("End date must be after start date");
            if (model.StartDate <= DateTime.Now) return Result.Validation("Start date must be in the future");
            if (model.Capacity < 1 || model.Capacity > 25) return Result.Validation("Capacity must be between 1 and 25");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, false, ct);
            if (trainer is null) return Result.NotFound("Trainer not found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId, false, ct);
            if (category is null) return Result.NotFound("Category not found");

            var isValid = Enum.TryParse<Specialty>(category.CategoryName, true, out var specialty);
            if (!isValid || trainer.Specialty != specialty) return Result.Validation("Trainer specialty does not match the category");

            var trainerBusy = await _unitOfWork.GetRepository<Session>()
                .AnyAsync(s => s.TrainerId == model.TrainerId && s.StartDate < model.EndDate && s.EndDate > model.StartDate, ct);
            if (trainerBusy) return Result.Fail("Trainer is not free in this time slot");

            var session = _mapper.Map<Session>(model);
            _unitOfWork.GetRepository<Session>().Add(session);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to create session");
        }

        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id, false, ct);
            if (session is null) return Result<UpdateSessionViewModel>.NotFound("Session not found");

            if (session.StartDate <= DateTime.Now)
                return Result<UpdateSessionViewModel>.Fail("Only upcoming sessions can be updated");

            return Result<UpdateSessionViewModel>.Ok(_mapper.Map<UpdateSessionViewModel>(session));
        }

        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id, true, ct);
            if (session is null) return Result.NotFound("Session not found");

            if (session.StartDate <= DateTime.Now) return Result.Fail("Only upcoming sessions can be updated");
            if (model.EndDate <= model.StartDate) return Result.Validation("End date must be after start date");
            if (model.StartDate <= DateTime.Now) return Result.Validation("Start date must be in the future");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, false, ct);
            if (trainer is null) return Result.NotFound("Trainer not found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryId, false, ct);
            if (category is null) return Result.NotFound("Category not found");

            var isValid = Enum.TryParse<Specialty>(category.CategoryName, true, out var specialty);
            if (!isValid || trainer.Specialty != specialty) return Result.Validation("Trainer specialty does not match the category");

            var trainerBusy = await _unitOfWork.GetRepository<Session>()
                .AnyAsync(s => s.Id != id && s.TrainerId == model.TrainerId && s.StartDate < model.EndDate && s.EndDate > model.StartDate, ct);
            if (trainerBusy) return Result.Fail("Trainer is not free in this time slot");

            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;
            _unitOfWork.GetRepository<Session>().Update(session);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to update session");
        }

        public async Task<Result> RemoveSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(id, true, ct);
            if (session is null) return Result.NotFound("Session not found");

            if (session.StartDate <= DateTime.Now && session.EndDate >= DateTime.Now)
                return Result.Fail("Can't delete an ongoing session");

            _unitOfWork.GetRepository<Session>().Delete(session);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to delete session");
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainerForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoryForDropDownAsync(CancellationToken ct = default)
        {
            var categories = await _unitOfWork.GetRepository<Category>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(categories);
        }
    }
}
