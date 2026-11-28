using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private GymDbContext _dbcontext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbcontext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbcontext.Memeberships.AnyAsync(predicate,ct);
        }
    }
}
