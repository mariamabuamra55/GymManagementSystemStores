using GymManagementSystemStores.Entities;
using System.Linq.Expressions;

namespace GymManagementSystemStores.RepositoriesContract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct=default );

        Task<Member?> GetMemberbyIdWithCurrentOrUpcomingPlanAsync(int memberId, DateTime now, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);

        Task<int>AddAsync(Member member, CancellationToken ct = default);
        
        Task<Member?>FirstOrDefault(Expression<Func<Member, bool>> predicate= default!,bool tracking = false, CancellationToken ct= default!);

        Task<int> UpdateMemberAsync( CancellationToken ct = default);

        
    }
}
