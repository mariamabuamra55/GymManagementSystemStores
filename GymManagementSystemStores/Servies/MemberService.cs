using AutoMapper;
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

        public async Task<bool> CreateMemnerAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            //member must be older than 16 years
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);

            if(!isOldEnough)
                return false;
           
            //email and phone number must be unique
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email ))
                return false;       

            if(await _memberRepository.AnyAsync(m => m.PhoneNumber == model.Phone))
                return false;

            var member = _mapper.Map<Member>(model);

            var result = await _memberRepository.AddAsync(member, ct);
            return result > 0;
        }

        public async Task<UpdateMemberViewModel?> GetMemberForUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, tracking: false, ct);
            if (member is null)
                return null!;

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, tracking: true, ct);
            if (member is null)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return false;

            if(await _memberRepository.AnyAsync(m => m.PhoneNumber == model.Phone && m.Id != id, ct))
                return false;

            //map overload(src, dest)copy source to destination without creating new instance of destination
            // _mapper.Map<UpdateMemberViewModel,Member>(model,member);
            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.UtcNow;
            var result = await _memberRepository.UpdateMemberAsync(ct);
            return result > 0;
        }
    }

        
    
}
