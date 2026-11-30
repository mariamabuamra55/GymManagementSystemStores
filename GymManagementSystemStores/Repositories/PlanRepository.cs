using GymManagementSystemStores.DbContexts;
using GymManagementSystemStores.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystemStores.RepositoriesContract;
using System.Linq.Expressions;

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

        public async Task<Plan> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            //search id and ct 
            //var plan = await _dbcontext.Plans.AsNoTracking().FirstAsync(p => p.Id == id, ct);
            // old way to search by id 
            //var plan = await _dbcontext.Plans.AsNoTracking().FirstAsync(new object[] { id }, ct);
            var plan = await _dbcontext.Plans.FindAsync([id], ct);
            return plan;
        }

        public async Task<int> UpdateAsync(Plan plan ,CancellationToken ct=default)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct) ;
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }

        }
    }
}
