using GymManagement.BLL.VIewModels.TrainerViewModels;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default);

        Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default);

        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);

        Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default);

        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);
    }
}
