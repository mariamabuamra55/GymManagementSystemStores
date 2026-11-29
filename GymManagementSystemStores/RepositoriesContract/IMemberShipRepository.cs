using GymManagementSystemStores.DbContexts;
using GymManagementSystemStores.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystemStores.RepositoriesContract;
using System.Linq.Expressions;
namespace GymManagementSystemStores.RepositoriesContract
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
