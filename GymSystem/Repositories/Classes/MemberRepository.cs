using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                    .Include(m => m.MemberShips.Where(mp => mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1))
                    .ThenInclude(m => m.Plan)
                        .FirstOrDefaultAsync(m => m.Id == memberId);
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return _set.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
