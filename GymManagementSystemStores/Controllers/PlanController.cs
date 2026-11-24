using GymManagementSystemStores.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemStores.Controllers
{
    public class PlanController : Controller
    {
        private GymManagementSystemDbContext dbcontext=new GymManagementSystemDbContext();
        public async Task<IActionResult> Index()
        {
            var plans = await dbcontext.Plans.ToListAsync();
            return View(plans);
        }
        public IActionResult IndexTest()
        {
            //Views/Plan/IndexTest.cshtml
            return View(); //return view with  same action name 

            //Views/Plan/Test.cshtml
            //return View("Test"); return view with  different view name

            // return View(new Member() { Id = 10 }); //return view with model data

            // return View("Test", new Member() { Id = 10 }); //return view with different view name and model data



        }
    }
}
