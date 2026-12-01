using GymManagementSystemStores.RepositoriesContract;
using GymManagementSystemStores.Servies.Contract;
using GymManagementSystemStores.Repositories;
using GymManagementSystemStores.Entities;
using GymManagementSystemStores.ViewModels.PlanViewModels;
using System.Drawing.Text;
namespace GymManagementSystemStores.Servies
{
    public class PlanServies : IPlanServies
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanServies(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlan(CancellationToken ct = default)
        {
            /* Use repositary to get data from database insted of using dbcontext directly*/
            var plans = await _planRepository.GetAllPlansAsync(ct);
            var planViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                DurationDays = p.DurationDays,
                Price = p.Price,
                Description = p.Description,
                IsActive = p.IsActive
            });
            return planViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdate(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            //plan null =>No edit or plan isinActive =>No edit
            if (plan is null || !plan.IsActive)
            {
                return null;
                //in controller
                //TempData["ErrorMessage"] = "This plan cannot be updated because it is either inactive or not found.";
                //return RedirectToAction(nameof(Index));
            }


            // retrive membership has plan id from membership Cheack EndDate > DateTime.Now
            

            if (await HasCurrentActiveMemberShipAsync(id, ct))
            {
                return null;
                //in controller
                //plan has active membership =>No edit
                //TempData["ErrorMessage"] = "This plan cannot be edited while it has active or upcoming memberships.";
                //return RedirectToAction(nameof(Index));

            }
            var planToUpdate = new UpdatePlanViewModel()
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };

            return planToUpdate;
        }

     
        public async Task<bool> UpdatePlan(int id, UpdatePlanViewModel Updatedplan, CancellationToken ct = default)
        {
            #region Bussiness Rules

            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            //plan null =>No edit or plan isinActive =>No edit
            if (plan is null || !plan.IsActive)
            {
                return false;
                //in controller
                //TempData["ErrorMessage"] = "This plan cannot be updated because it is either inactive or not found.";
                //return RedirectToAction(nameof(Index));
            }

            // retrive membership has plan id from membership Cheack EndDate > DateTime.Now


            if (await HasCurrentActiveMemberShipAsync(id, ct))
            {
                return false;
                //plan has active membership =>No edit
                //TempData["ErrorMessage"] = "This plan cannot be edited while it has active or upcoming memberships.";
                //return RedirectToAction(nameof(Index));
            }

            plan.Price = Updatedplan.Price;
            plan.Description = Updatedplan.Description;
            plan.DurationDays = Updatedplan.DurationDays;

            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;
            return result;
        }

            #endregion

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || (plan.IsActive && await HasCurrentActiveMemberShipAsync(planId, ct)))
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
           
            return await _planRepository.UpdateAsync(ct) > 0;
        }

        #region private method
        private async Task<bool> HasCurrentActiveMemberShipAsync(int Planid, CancellationToken ct = default)
       
            {
                var isActiveMembership = await _memberShipRepository.AnyAsync(m => m.PlanId == Planid && m.EndDate > DateTime.Now, ct);
                   return isActiveMembership;
            }
        
        #endregion
    
    }
}
