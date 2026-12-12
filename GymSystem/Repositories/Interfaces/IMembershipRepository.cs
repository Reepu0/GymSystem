using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<List<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership,bool>>? predicate = null, CancellationToken ct = default);

        Task<DateTime?> GetLatestEndDateAsync(int member, DateTime now, CancellationToken ct = default);
    }
}
