using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.TrainerViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> _trainerRepository;

        public TrainerService(IGenericRepository<Trainer> trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(false, ct);
            if (!trainers.Any()) return [];

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                DateOfBirth = t.DateOfBirth,
                Specialty = t.Specialty,
                Address = $"{t.Address.BuildingNumber} - {t.Address.Street} - {t.Address.City}"
            });
        }

        public async Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, false, ct);
            if (trainer is null) return null;

            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth,
                Specialty = trainer.Specialty,
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}"
            };
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var emailExists = await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct);
            var phoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct);
            if (emailExists || phoneExists) return false;

            var trainer = new Trainer
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Specialty = model.Specialty,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City
                }
            };

            var result = await _trainerRepository.AddAsync(trainer);
            return result > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, false, ct);
            if (trainer is null) return null;

            return new TrainerToUpdateViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City,
                Specialty = trainer.Specialty
            };
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, true, ct);
            if (trainer is null) return false;

            var emailExists = await _trainerRepository.AnyAsync(t => t.Id != id && t.Email == model.Email, ct);
            if (emailExists) return false;

            var phoneExists = await _trainerRepository.AnyAsync(t => t.Id != id && t.Phone == model.Phone, ct);
            if (phoneExists) return false;

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Specialty = model.Specialty;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;
            trainer.UpdatedAt = DateTime.Now;

            var result = await _trainerRepository.UpdateAsync(trainer);
            return result > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, false, ct);
            if (trainer is null) return false;

            var result = await _trainerRepository.DeleteAsync(trainer);
            return result > 0;
        }
    }
}
