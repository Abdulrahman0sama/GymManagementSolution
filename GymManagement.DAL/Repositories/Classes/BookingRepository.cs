using GymManagement.DAL.Data.DbContexts;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DAL.Repositories.Classes
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        private readonly GymDbContext _dbContext;

        public BookingRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Booking>> GetMembersBySessionIdAsync(int sessionId, CancellationToken ct = default)
        {
            return await _dbContext.Bookings
                .AsNoTracking()
                .Include(b => b.Member)
                .Where(b => b.SessionId == sessionId)
                .ToListAsync(ct);
        }
    }
}
