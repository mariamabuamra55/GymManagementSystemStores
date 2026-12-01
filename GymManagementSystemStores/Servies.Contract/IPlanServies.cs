using GymManagementSystemStores.ViewModels.PlanViewModels;


namespace GymManagementSystemStores.Servies.Contract
{
    public interface IPlanServies
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlan(CancellationToken ct=default);
        Task<UpdatePlanViewModel?> GetPlanToUpdate (int id, CancellationToken ct = default);
        Task<bool> UpdatePlan(int id, UpdatePlanViewModel updatePlan, CancellationToken ct = default);

        Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default);
    }
}
