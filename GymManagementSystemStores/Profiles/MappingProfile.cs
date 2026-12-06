using AutoMapper;
using System.Diagnostics.Tracing;
using GymManagementSystemStores.Models;
using GymManagementSystemStores.ViewModels;
using GymManagementSystemStores.ViewModels.MemberViewModel;
using GymManagementSystemStores.Entities;
namespace GymManagementSystemStores.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //here we can define our mapping configuration rules how to map
            //Basic mapping between Member and MemberViewModel valuse in source and destination properties should be same
            CreateMap<Member, MemberViewModel>().ReverseMap()
           .ForMember(dest => dest.Gender, 
            options => options.MapFrom(src => src.Gender.ToString()));//by default automapper will not map enum to string simple property

            // CreateMap<Member, MemberDetailsViewModel>().ReverseMap();



        }
    }
}
