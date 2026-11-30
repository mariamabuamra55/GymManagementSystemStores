using GymManagementSystemStores.DbContexts;
using GymManagementSystemStores.Entities;
using GymManagementSystemStores.Reposities;
using GymManagementSystemStores.RepositoriesContract;
using GymManagementSystemStores.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace GymManagementSystemStores.Controllers
{
    public class PlanController :Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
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
        public PlanController( IPlanRepository planRepository,IMemberShipRepository memberShipRepository) //ctrl . create and assign field to constructor parameter
        {

            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        
        #region After make Repository solve s only in solid 
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {

            /* Use repositary to get data from database insted of using dbcontext directly*/
            var plans = await _planRepository.GetAllPlansAsync(ct);
            var planViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                DurationDays = p.DurationDays,
                Price=p.Price,
                Description=p.Description,
                IsActive = p.IsActive
            });

            return View(planViewModels);
        }
        #endregion

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            
            //plan null =>No edit or plan isinActive =>No edit
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan cannot be updated because it is either inactive or not found.";
                return RedirectToAction(nameof(Index));
            }


            // retrive membership has plan id from membership Cheack EndDate > DateTime.Now
            var isActiveMembership = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (isActiveMembership)
            {
                //plan has active membership =>No edit
                TempData["ErrorMessage"] = "This plan cannot be edited while it has active or upcoming memberships.";
                return RedirectToAction(nameof(Index));
            }
            var planToUpdate = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
           
            return View(planToUpdate);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel Updatedplan, CancellationToken ct = default)
        {
            #region Modele validation

            if (!ModelState.IsValid)
            {
                return View(Updatedplan);
            }

            #endregion
            #region Bussiness Rules

            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            //plan null =>No edit or plan isinActive =>No edit
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan cannot be updated because it is either inactive or not found.";
                return RedirectToAction(nameof(Index));
            }

            // retrive membership has plan id from membership Cheack EndDate > DateTime.Now
            var isActiveMembership = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (isActiveMembership)
            {
                //plan has active membership =>No edit
                TempData["ErrorMessage"] = "This plan cannot be edited while it has active or upcoming memberships.";
                return RedirectToAction(nameof(Index));
            } 

            plan.Price = Updatedplan.Price;
            plan.Description = Updatedplan.Description;
            plan.DurationDays = Updatedplan.DurationDays;

            plan.UpdatedAt = DateTime.Now;


            #endregion

            var result = await _planRepository.UpdateAsync(ct) > 0;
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

    }
}
