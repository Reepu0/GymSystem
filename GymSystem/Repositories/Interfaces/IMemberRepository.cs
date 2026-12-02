using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct);

        Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);

        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now,CancellationToken ct = default);
    }
}
