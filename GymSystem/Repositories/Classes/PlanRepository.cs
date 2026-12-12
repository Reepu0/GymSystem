using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Plan> query = _dbContext.Plans;

            if (predicate != null) query = query.Where(predicate);

            return await query.AsNoTracking().ToListAsync();

        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
