using GymManagementSystemStores.DbContexts;
using GymManagementSystemStores.Entities;
using GymManagementSystemStores.RepositoriesContract;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemStores.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymManagementSystemDbContext _dbcontext;

        public MemberRepository(GymManagementSystemDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberbyIdWithCurrentOrUpcomingPlanAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbcontext.Members
                .AsNoTracking()
                .Include(m => m.Memberships
                    .Where(ms => ms.StartDate >= now) // active or upcoming plans
                    .OrderBy(ms => ms.StartDate)
                    .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }
    }
}