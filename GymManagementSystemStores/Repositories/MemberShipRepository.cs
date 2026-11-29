using GymManagementSystemStores.DbContexts;
using GymManagementSystemStores.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystemStores.RepositoriesContract;
using System.Linq.Expressions;
namespace GymManagementSystemStores.Repositories
{
    public class MemberShipRepository: IMemberShipRepository
    {
        private readonly GymManagementSystemDbContext _dbcontext;
        public MemberShipRepository(GymManagementSystemDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbcontext.Memberships.AnyAsync(predicate, ct);
        }
    }
}
