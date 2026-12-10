using AutoMapper;
using System.Diagnostics.Tracing;
using GymManagementSystemStores.Models;
using GymManagementSystemStores.ViewModels;
using GymManagementSystemStores.ViewModels.MemberViewModel;
using GymManagementSystemStores.Entities;
using Microsoft.EntityFrameworkCore;


namespace GymManagementSystemStores.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember(); 
        }
       private void MapMember()
        {
            //here we can define our mapping configuration rules how to map
            //Basic mapping between Member and MemberViewModel valuse in source and destination properties should be same
            CreateMap<Member, MemberViewModel>()
           .ForMember(dest => dest.Gender,
            options => options.MapFrom(src => src.Gender.ToString()));//by default automapper will not map enum to string simple property

            //CreateMap<Member, MemberDetailsViewModel>()
            //    .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToShortDateString()))
            //    .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.buildingNumber}-{src.Address.street}-{src.Address.city}"))
            //    .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Memberships.Select(ms => ms.Plan.Name).FirstOrDefault()))
            //    .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.Memberships.Select(ms => ms.Status).FirstOrDefault()))
            //    .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.Memberships.Select(ms => ms.StartDate.ToShortDateString()).FirstOrDefault()))
            //    .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.Memberships.Select(ms => ms.EndDate.ToShortDateString()).FirstOrDefault()));
            CreateMap<Member, MemberDetailsViewModel>()
                  .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                  .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                  .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.buildingNumber}-{src.Address.street}-{src.Address.city}"))
                  .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Memberships.Select(ms => ms.Plan.Name).FirstOrDefault()))
                  .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.Memberships.Any() ? src.Memberships.First().StartDate.ToShortDateString() : null))
                  .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.Memberships.Any() ? src.Memberships.First().EndDate.ToShortDateString() : null))
                  .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.Memberships.Any() ? src.Memberships.First().Status.ToString() : null));

            CreateMap<CreateMemberViewModel, Member>()
                 .ForMember(dest => dest.PhoneNumber, options => options.MapFrom(src => src.Phone))
                 .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address
                 {
                   buildingNumber = src.BuildingNumber,
                   street = src.Street!,
                   city = src.City!
                 }));

            CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(dest => dest.Phone, options => options.MapFrom(src => src.PhoneNumber))
            .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.buildingNumber))
            .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.street))
            .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.city));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.PhoneNumber, options => options.MapFrom(src => src.Phone))
                //.ForMember(dest => dest.Address, options => options.MapFrom(src => new Address
                //{ make new address object and map the properties from the source to the destination
                //    buildingNumber = src.BuildingNumber,
                //    street = src.Street!,
                //    city = src.City!
                //}));
                .AfterMap((src, dest) =>
                {
                    dest.Address.buildingNumber = src.BuildingNumber;
                    dest.Address.street = src.Street!;
                    dest.Address.city = src.City!;
                });
        }
    }
}
