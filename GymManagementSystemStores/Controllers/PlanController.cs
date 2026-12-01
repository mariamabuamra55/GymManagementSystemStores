using GymManagementSystemStores.DbContexts;
using GymManagementSystemStores.Entities;
using GymManagementSystemStores.Reposities;
using GymManagementSystemStores.RepositoriesContract;
using GymManagementSystemStores.Servies.Contract;
using GymManagementSystemStores.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace GymManagementSystemStores.Controllers
{
    public class PlanController :Controller
    {
        private readonly IPlanServies _planServies;
        #region After use servies controller call servies not Repository
        //private readonly IPlanRepository _planRepository;
        //private readonly IMemberShipRepository _memberShipRepository; 
        #endregion
        #region old ways before DI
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
        #region Drop to D in solid use low level module in high level module
        //private PlanRepository planRepository=new PlanRepository(); 
        #endregion
        #region solve D in Solid and S and L AND O use interface in high level module and low level module
        // manually create object of repository class and assign to interface reference variable
        //  private IPlanRepository planRepository = new PlanRepository();
        #endregion
        #endregion

        //create object automatically by DI and assign to interface reference variable
        public PlanController(IPlanServies planServies) //ctrl . create and assign field to constructor parameter
        {
            _planServies = planServies;
        }
        
        #region After make Repository solve s only in solid 
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planViewModels = await _planServies.GetAllPlan(ct);
            return View(planViewModels);
        }
        #endregion

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            
           var planToUpdate = await _planServies.GetPlanToUpdate(id, ct);
            if (planToUpdate is null)
            {
                TempData["ErrorMessage"] = "This plan cannot be updated because it is either inactive or not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(planToUpdate);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel Updatedplan, CancellationToken ct = default)
        {
            #region Modele validation

            if (!ModelState.IsValid)
            {
                return View(Updatedplan);
            }

            #endregion
            
            var result = await _planServies.UpdatePlan(id, Updatedplan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "plan updated succesfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("","plan cannot be updated succesfully"); //custom global error
                return View(Updatedplan);
            }
            
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await _planServies.ToggleActivationAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "plan status updated succesfully";
            }
            else
            {
                TempData["ErrorMessage"] = "plan status cannot be updated succesfully";
            }
           
            return RedirectToAction(nameof(Index));
        }


    }
}
