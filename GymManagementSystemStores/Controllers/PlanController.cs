using GymManagementSystemStores.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagementSystemStores.Reposities;

namespace GymManagementSystemStores.Controllers
{
    public class PlanController : Controller
    {
        #region Drop s in solid
        //private GymManagementSystemDbContext dbcontext = new GymManagementSystemDbContext();
        //public async Task<IActionResult> Index()
        //{
        //    var plans = await dbcontext.Plans.ToListAsync();
        //    return View(plans);
        //}
        //public IActionResult IndexTest()
        //{
        //    //Views/Plan/IndexTest.cshtml
        //    return View(); //return view with  same action name 

        //    //Views/Plan/Test.cshtml
        //    //return View("Test"); return view with  different view name

        //    // return View(new Member() { Id = 10 }); //return view with model data

        //    // return View("Test", new Member() { Id = 10 }); //return view with different view name and model data

        //} 
        #endregion
        #region After make Repository

        private PlanRepository planRepository=new PlanRepository();
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {

            /* Use repositary to get data from database insted of using dbcontext directly*/
            var plans = await planRepository.GetAllPlansAsync(ct);
            return View(plans);
        }
        #endregion


    }
}
