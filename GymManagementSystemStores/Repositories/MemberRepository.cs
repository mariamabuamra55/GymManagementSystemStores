
using GymManagementSystemStores.DbContexts;
using GymManagementSystemStores.Entities;
using GymManagementSystemStores.RepositoriesContract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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

        public Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return _dbcontext.Members.AnyAsync(predicate, ct);
        }

        public Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbcontext.Members.Add(member);
            return _dbcontext.SaveChangesAsync(ct);
        }

        public async Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate = default!, bool tracking = false, CancellationToken ct = default)
        {
            return tracking
                ? await _dbcontext.Members.FirstOrDefaultAsync(predicate, ct)
                : await _dbcontext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct);
        }

        

        public  async Task<int> UpdateMemberAsync(CancellationToken ct = default)
        {
            return await SaveAllAsync(ct);
        }

        public async Task<int> SaveAllAsync(CancellationToken ct = default)
        {
            try
            {
                 return await _dbcontext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
   
    }
}