using GymManagementSystemStores.ViewModels.MemberViewModel;
namespace GymManagementSystemStores.Servies.Contract
{
    public interface IMemberService
    {
        //get all members id , name , email, phone number, gender
        
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        //get all mermber detailsWith plan[active - upcoming]if member exists
        Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id,DateTime now ,CancellationToken ct = default);
    }
}
