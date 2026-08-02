using GymManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync( bool tracking= false,CancellationToken ct= default);
        Task<Plan?> GetPlanByIdAsync(int id, bool tracking = false, CancellationToken ct = default);
        Task<int> AddAsync(Plan plan, CancellationToken ct = default);
        Task UpdateAsync(Plan plan, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);

    }
}
