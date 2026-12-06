using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystemStores.Entities;
using GymManagementSystemStores.RepositoriesContract;
using GymManagementSystemStores.Servies.Contract;
using GymManagementSystemStores.ViewModels.MemberViewModel;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Tracing;

namespace GymManagementSystemStores.Servies
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            //return members.Select(m => new MemberViewModel
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.PhoneNumber,
            //    Gender = m.Gender.ToString()
            //});
            //Source and destination 
            /*_mapper.Map<IEnumerable<Member>,IEnumerable<MemberViewModel>>(members);*/

            var memberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);  // destination
            return memberViewModels;
        }
        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id,DateTime now, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberbyIdWithCurrentOrUpcomingPlanAsync(id, now, ct);
            if (member == null)
            {
                return null;
            }
            //var currentMembership = member.Memberships.FirstOrDefault();
            //var memberDetailsToReturn = new MemberDetailsViewModel
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.PhoneNumber,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address.buildingNumber}-{member.Address.street}-{member.Address.city}",
            //    PlanName = currentMembership?.Plan?.Name,
            //    MembershipStatus = currentMembership?.Status,
            //    MembershipStartDate = currentMembership?.StartDate.ToShortDateString(),
            //    MembershipEndDate = currentMembership?.EndDate.ToShortDateString()
            //};
           
            return _mapper.Map<MemberDetailsViewModel>(member);

        }
    }

        
    
}
