using GymManagementSystemStores.Entities;

namespace GymManagementSystemStores.RepositoriesContract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct=default );

        Task<Member?> GetMemberbyIdWithCurrentOrUpcomingPlanAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
