using Assinment_MVC3.Models;
using AutoMapper;

namespace Assinment_MVC3.Mappings
{
    public class GymProfile : Profile
    {
        public GymProfile()
        {
            CreateMap<Plan, UpdatePlanViewModel>();
            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(destination => destination.Name, options => options.Ignore())
                .ForMember(destination => destination.Id, options => options.Ignore())
                .ForMember(destination => destination.IsActive, options => options.Ignore())
                .ForMember(destination => destination.CreatedAt, options => options.Ignore())
                .ForMember(destination => destination.UpdatedAt, options => options.Ignore())
                .ForMember(destination => destination.Memberships, options => options.Ignore());

            CreateMap<Member, MemberViewModel>()
                .ForMember(destination => destination.Gender, options => options.MapFrom(source => source.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .IncludeBase<Member, MemberViewModel>()
                .ForMember(destination => destination.DateOfBirth, options => options.MapFrom(source => source.DateOfBirth.ToShortDateString()))
                .ForMember(destination => destination.Address, options => options.MapFrom(source =>
                    source.Address.BuildingNumber + " - " + source.Address.Street + " - " + source.Address.City))
                .ForMember(destination => destination.PlanName, options => options.MapFrom(source => PlanName(source)))
                .ForMember(destination => destination.MembershipStatus, options => options.MapFrom(source => MembershipStatus(source)))
                .ForMember(destination => destination.MembershipStartDate, options => options.MapFrom(source => MembershipStart(source)))
                .ForMember(destination => destination.MembershipEndDate, options => options.MapFrom(source => MembershipEnd(source)));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(destination => destination.DateOfBirth, options => options.MapFrom(source => source.DateOfBirth.GetValueOrDefault()))
                .ForMember(destination => destination.Gender, options => options.MapFrom(source => source.Gender.GetValueOrDefault()))
                .ForMember(destination => destination.Address, options => options.MapFrom(source => new Address
                {
                    BuildingNumber = source.BuildingNumber,
                    Street = source.Street,
                    City = source.City
                }))
                .ForMember(destination => destination.Id, options => options.Ignore())
                .ForMember(destination => destination.Photo, options => options.Ignore())
                .ForMember(destination => destination.JoinDate, options => options.Ignore())
                .ForMember(destination => destination.CreatedAt, options => options.Ignore())
                .ForMember(destination => destination.UpdatedAt, options => options.Ignore())
                .ForMember(destination => destination.Memberships, options => options.Ignore());

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(destination => destination.BuildingNumber, options => options.MapFrom(source => source.Address.BuildingNumber))
                .ForMember(destination => destination.Street, options => options.MapFrom(source => source.Address.Street))
                .ForMember(destination => destination.City, options => options.MapFrom(source => source.Address.City));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(destination => destination.Name, options => options.Ignore())
                .ForMember(destination => destination.Id, options => options.Ignore())
                .ForMember(destination => destination.DateOfBirth, options => options.Ignore())
                .ForMember(destination => destination.Gender, options => options.Ignore())
                .ForMember(destination => destination.Photo, options => options.Ignore())
                .ForMember(destination => destination.JoinDate, options => options.Ignore())
                .ForMember(destination => destination.CreatedAt, options => options.Ignore())
                .ForMember(destination => destination.UpdatedAt, options => options.Ignore())
                .ForMember(destination => destination.Memberships, options => options.Ignore())
                .ForPath(destination => destination.Address.BuildingNumber, options => options.MapFrom(source => source.BuildingNumber))
                .ForPath(destination => destination.Address.Street, options => options.MapFrom(source => source.Street))
                .ForPath(destination => destination.Address.City, options => options.MapFrom(source => source.City));

            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(destination => destination.Specialty, options => options.MapFrom(source => source.Specialties))
                .ForMember(destination => destination.Address, options => options.MapFrom(source =>
                    source.Address.BuildingNumber + " - " + source.Address.Street + " - " + source.Address.City))
                .ForMember(destination => destination.Initials, options => options.MapFrom(source => Initials(source.Name)));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .IncludeBase<Trainer, TrainerViewModel>()
                .ForMember(destination => destination.Gender, options => options.MapFrom(source => source.Gender.ToString()))
                .ForMember(destination => destination.DateOfBirth, options => options.MapFrom(source => source.DateOfBirth.ToShortDateString()))
                .ForMember(destination => destination.HireDate, options => options.MapFrom(source => source.HireDate.ToString("d MMM yyyy")));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(destination => destination.Specialties, options => options.MapFrom(source => source.Specialty.GetValueOrDefault().ToString()))
                .ForMember(destination => destination.DateOfBirth, options => options.MapFrom(source => source.DateOfBirth.GetValueOrDefault()))
                .ForMember(destination => destination.Gender, options => options.MapFrom(source => source.Gender.GetValueOrDefault()))
                .ForMember(destination => destination.Address, options => options.MapFrom(source => new Address
                {
                    BuildingNumber = source.BuildingNumber,
                    Street = source.Street,
                    City = source.City
                }))
                .ForMember(destination => destination.Id, options => options.Ignore())
                .ForMember(destination => destination.HireDate, options => options.Ignore())
                .ForMember(destination => destination.CreatedAt, options => options.Ignore())
                .ForMember(destination => destination.UpdatedAt, options => options.Ignore())
                .ForMember(destination => destination.Sessions, options => options.Ignore());

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(destination => destination.Specialty, options => options.MapFrom(source => ParseSpecialty(source.Specialties)))
                .ForMember(destination => destination.BuildingNumber, options => options.MapFrom(source => source.Address.BuildingNumber))
                .ForMember(destination => destination.Street, options => options.MapFrom(source => source.Address.Street))
                .ForMember(destination => destination.City, options => options.MapFrom(source => source.Address.City));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(destination => destination.Specialties, options => options.MapFrom(source => source.Specialty.GetValueOrDefault().ToString()))
                .ForMember(destination => destination.Name, options => options.Ignore())
                .ForMember(destination => destination.Id, options => options.Ignore())
                .ForMember(destination => destination.DateOfBirth, options => options.Ignore())
                .ForMember(destination => destination.Gender, options => options.Ignore())
                .ForMember(destination => destination.HireDate, options => options.Ignore())
                .ForMember(destination => destination.CreatedAt, options => options.Ignore())
                .ForMember(destination => destination.UpdatedAt, options => options.Ignore())
                .ForMember(destination => destination.Sessions, options => options.Ignore())
                .ForPath(destination => destination.Address.BuildingNumber, options => options.MapFrom(source => source.BuildingNumber))
                .ForPath(destination => destination.Address.Street, options => options.MapFrom(source => source.Street))
                .ForPath(destination => destination.Address.City, options => options.MapFrom(source => source.City));
        }

        private static Membership? CurrentMembership(Member member)
        {
            var now = DateTime.Now;
            return member.Memberships
                .Where(membership => membership.EndDate > now)
                .OrderBy(membership => membership.StartDate)
                .FirstOrDefault();
        }

        private static string? PlanName(Member member)
        {
            return CurrentMembership(member)?.Plan.Name;
        }

        private static string? MembershipStatus(Member member)
        {
            var membership = CurrentMembership(member);
            if (membership is null)
            {
                return null;
            }

            return membership.StartDate <= DateTime.Now ? "Active" : "Upcoming";
        }

        private static string? MembershipStart(Member member)
        {
            return CurrentMembership(member)?.StartDate.ToShortDateString();
        }

        private static string? MembershipEnd(Member member)
        {
            return CurrentMembership(member)?.EndDate.ToShortDateString();
        }

        private static string Initials(string name)
        {
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return string.Concat(parts.Take(2).Select(part => char.ToUpperInvariant(part[0])));
        }

        private static Specialty? ParseSpecialty(string? value)
        {
            return Enum.TryParse<Specialty>(value, out var specialty) ? specialty : null;
        }
    }
}
