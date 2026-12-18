using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entities;
using MVC.Repositories.Interfaces;
using MVC.ViewModel.Members;
using MVC.ViewModel.Memberships;
using MVC.ViewModel.Sessions;
using MVC.ViewModel.Trainers;

namespace MVC.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTrainer();
            MapMembership();
            MapSession();

        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
              .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
              .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
              .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber},{src.Address.Street}, {src.Address.City}"))
              .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Memberships.FirstOrDefault().Plan.Name))
              .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.Memberships.FirstOrDefault().Status))
              .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.Memberships.FirstOrDefault().StartDate.ToString()))
              .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.Memberships.FirstOrDefault().EndDate.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street

                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, options => options.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                });

        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialties, options => options.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Specialties, options => options.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.HireDate, options => options.MapFrom(src => src.HireDate.ToString()));

            CreateMap<Trainer, TrainerUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City));

            CreateMap<TrainerUpdateViewModel, Trainer>()
                .ForMember(dest => dest.Name, options => options.Ignore())
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));



        }

        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.MemberName, options => options.MapFrom(src => src.Member.Name));

            CreateMap<Member, MemberSelectViewModel>();
            CreateMap<Plan, PlanSelectViewModel>();
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, options => options.MapFrom(src => src.Trainer.Name));

            CreateMap<Session, UpdateSessionViewModel>();

            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<UpdateSessionViewModel, Session>();

            CreateMap<Trainer, TrainerSelectViewModel>();
        }

    }
}