using GymManagementSystemStores.DbContexts;
using GymManagementSystemStores.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystemStores.RepositoriesContract;

namespace GymManagementSystemStores.Reposities
{
    public class PlanRepository : IPlanRepository
    {
        #region create object of dbcontext manually without using DI
        //create object of dbcontext class to access database tables manually without using DI
        // private GymManagementSystemDbContext dbcontext = new GymManagementSystemDbContext(); 
        #endregion

        #region create object of dbcontext automatically by using DI
        private readonly GymManagementSystemDbContext _dbcontext;

        public PlanRepository(GymManagementSystemDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        #endregion
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken Ct = default)
        {
           var plans = await _dbcontext.Plans.AsNoTracking().ToListAsync(Ct);
           return plans;
        }
    }
}
