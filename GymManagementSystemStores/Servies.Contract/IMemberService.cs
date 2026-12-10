using GymManagementSystemStores.ViewModels.MemberViewModel;
using System.Linq.Expressions;
namespace GymManagementSystemStores.Servies.Contract
{
    public interface IMemberService
    {
        //get all members id , name , email, phone number, gender
        
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        //get all mermber detailsWith plan[active - upcoming]if member exists
        Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id,DateTime now ,CancellationToken ct = default);

        Task<bool>CreateMemnerAsync(CreateMemberViewModel model, CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberForUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);
        //Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
    }
}
