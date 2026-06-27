using AutoMapper;
using GymManagementBLL.ViewModels.MembershipViewModels;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.BLL.ViewModels.PlanViewModels;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using GymManagementSystem.BLL.ViewModels.TrainerViewModel;
using GymManagementSystem.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapSession();
            MapPlan();
            MapTrainer();
            MapMemberships();
        }
        private void MapMember()
        {
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, option => option.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, option => option.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address, option => option.MapFrom(src => $"{src.Address.BuilingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, option => option.MapFrom(src => src.Gender.ToString()));

            CreateMap<HealthRecord, HealthRecordViewModel>().ReverseMap();

            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, option => option.MapFrom(src => src.Address.BuilingNumber))
                .ForMember(dest => dest.Street, option => option.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, option => option.MapFrom(src => src.Address.City));

            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(dest => dest.Name, option => option.Ignore())
                .ForMember(dest => dest.Photo, option => option.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuilingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                });

            CreateMap<CreateMemberViewModel, Member>()
                 .ForMember(dest => dest.Address, option => option.MapFrom(src => new Address
                 {
                     BuilingNumber = src.BuidingNumber,
                     Street = src.Street,
                     City = src.City

                 }))
                 .ForMember(dest => dest.HealthRecord, option => option.MapFrom(src => src.HealthRecordViewModel));
        }
        private void MapSession()
        {
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Category, CategorySelectViewModel>();
            
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.CategoryName, option => option.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.TrainerName, option => option.MapFrom(src => src.Trainer.Name));
            
            CreateMap<Session , UpdateSessionViewModel>().ReverseMap();
        }
        private void MapPlan()
        {
            CreateMap<Plan, PlanViewModel>()
                .ForMember(dest => dest.PlanName, option => option.MapFrom(src => src.Name));

            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(dest => dest.PlanName, option => option.MapFrom(src => src.Name));

            CreateMap<UpdatePlanViewModel, Plan>();
        }
        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialties, option => option.MapFrom(src => src.Specialty.ToString()))
                .ForMember(dest => dest.Address, option => option.MapFrom(src => $"{src.Address.BuilingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.DateOfBirth, option => option.MapFrom(src => src.DateOfBirth.ToShortDateString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, option => option.MapFrom(src => new Address() { BuilingNumber = src.BuildingNumber, Street = src.Street, City = src.City }))
                .ForMember(dest => dest.Specialty, option => option.MapFrom(src => src.Specialties))
                .ForMember(dest => dest.UpdatedAt, option => option.MapFrom(src => DateTime.Now));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuilingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialty));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuilingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;

                });

                


                
                

        }
        private void MapMemberships()
        {
            CreateMap<Membership, MemberShipForMemberViewModel>()
                     .ForMember(dist => dist.MemberName, Option => Option.MapFrom(Src => Src.Member.Name))
                     .ForMember(dist => dist.PlanName, Option => Option.MapFrom(Src => Src.Plan.Name))
                     .ForMember(dist => dist.StartDate, Option => Option.MapFrom(X => X.CreatedAt));

            CreateMap<Membership, MemberShipViewModel>()
                     .ForMember(dist => dist.MemberName, Option => Option.MapFrom(Src => Src.Member.Name))
                     .ForMember(dist => dist.PlanName, Option => Option.MapFrom(Src => Src.Plan.Name))
                                          .ForMember(dist => dist.StartDate, Option => Option.MapFrom(X => X.CreatedAt));

            CreateMap<CreateMemberShipViewModel, Membership>();
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}
