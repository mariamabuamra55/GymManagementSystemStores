using GymManagementSystemStores.DbContexts;
using GymManagementSystemStores.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemStores.Reposities
{
    public class PlanRepository
    {
        private GymManagementSystemDbContext dbcontext=new GymManagementSystemDbContext();
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken Ct = default)
        {
           var plans = await dbcontext.Plans.AsNoTracking().ToListAsync(Ct);
           return plans;
        }
    }
}
