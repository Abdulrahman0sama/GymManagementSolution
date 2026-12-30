using GymManagement.DAL.Data.DbContexts;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.DAL.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<MemberShip>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMembershipsWithMembersAndPlansAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.Memberships
                .AsNoTracking()
                .Include(m => m.Member)
                .Include(m => m.Plan);

            if (predicate is not null) query = query.Where(predicate);

            return await query.ToListAsync(ct);
        }
    }
}
