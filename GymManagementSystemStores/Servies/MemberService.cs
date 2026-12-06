using GymManagementSystemStores.ViewModels.MemberViewModel;
using GymManagementSystemStores.Servies.Contract;
using GymManagementSystemStores.RepositoriesContract;
using GymManagementSystemStores.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemStores.Servies
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            return members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.PhoneNumber,
                Gender = m.Gender.ToString()
            });

        }
        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id,DateTime now, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberbyIdWithCurrentOrUpcomingPlanAsync(id, now, ct);
            if (member == null)
            {
                return null;
            }
            var currentMembership = member.Memberships.FirstOrDefault();
            var memberDetailsToReturn = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.PhoneNumber,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.buildingNumber}-{member.Address.street}-{member.Address.city}",
                PlanName = currentMembership?.Plan?.Name,
                MembershipStatus = currentMembership?.Status,
                MembershipStartDate = currentMembership?.StartDate.ToShortDateString(),
                MembershiptEndDate = currentMembership?.EndDate.ToShortDateString()
            };
            return memberDetailsToReturn;
        }
    }

        
    
}
