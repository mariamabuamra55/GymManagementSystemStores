namespace GymManagementSystemStores.ViewModels.MemberViewModel
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string? PlanName { get; set; }

        public String DateOfBirth { get; set; } = default;
        public string Address { get; set; } = default;
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershiptEndDate { get; set; }
    }
}
