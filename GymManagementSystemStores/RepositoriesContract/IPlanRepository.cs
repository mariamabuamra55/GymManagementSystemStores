using GymManagementSystemStores.Models;
using GymManagementSystemStores.Entities;
using System;
namespace GymManagementSystemStores.RepositoriesContract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);
    }
}
