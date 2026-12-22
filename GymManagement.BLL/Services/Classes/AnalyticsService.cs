using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.AnalyticsViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var members = _unitOfWork.GetRepository<Member>();
            var trainers = _unitOfWork.GetRepository<Trainer>();
            var sessions = _unitOfWork.GetRepository<Session>();

            return new AnalyticsViewModel
            {
                TotalMembers = await members.CountAsync(ct: ct),
                TotalActiveMembers = await members.CountAsync(m => m.Memberships.Any(ms => ms.EndDate > now), ct),
                TotalTrainers = await trainers.CountAsync(ct: ct),
                TotalUpcomingSessions = await sessions.CountAsync(s => s.StartDate > now, ct),
                TotalOngoingSessions = await sessions.CountAsync(s => s.StartDate <= now && s.EndDate >= now, ct),
                TotalCompletedSessions = await sessions.CountAsync(s => s.EndDate < now, ct)
            };
        }
    }
}
