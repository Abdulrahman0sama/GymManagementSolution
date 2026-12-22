using GymManagement.BLL.VIewModels.MemberViewModels;
using GymManagement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct =default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct =default);

        Task<MemberDetailsViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default);

        Task<HealthRecordViewModel?> GetHealthRecordByMemberIdAsync(int memberId, CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
    }
}
