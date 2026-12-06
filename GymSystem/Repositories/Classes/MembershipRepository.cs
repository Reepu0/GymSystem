using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership> ,IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Memebrships.AsNoTracking().Include(M => M.Plan).Include(M => M.Member);

            if (predicate is not null) query = query.Where(predicate);

            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }
    }
}
