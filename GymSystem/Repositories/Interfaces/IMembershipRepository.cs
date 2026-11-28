using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership,bool>> predicate, CancellationToken ct = default);
    }
}
