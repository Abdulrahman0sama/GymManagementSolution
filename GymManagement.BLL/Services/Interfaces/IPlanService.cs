using GymManagement.BLL.Common;
using GymManagement.BLL.VIewModels.PlanViewModels;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task<PlanDetailsViewModel?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<Result> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);
        Task<Result> UpdateStatusAsync(int id, CancellationToken ct = default);
    }
}
