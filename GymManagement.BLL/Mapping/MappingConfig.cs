using GymManagement.BLL.Services;
using GymManagement.BLL.ViewModels;
using GymManagement.DAL.Models;
using Mapster;

namespace GymManagement.BLL.Mapping;

public static class MappingConfig
{
    public static TypeAdapterConfig Create()
    {
        var config = new TypeAdapterConfig();
        config.NewConfig<Plan, PlanDto>().MapToConstructor(true);
        config.NewConfig<Plan, Plan>()
            .IgnoreNonMapped(true)
            .Map(d => d.Name, s => s.Name)
            .Map(d => d.Description, s => s.Description)
            .Map(d => d.Price, s => s.Price)
            .Map(d => d.DurationDays, s => s.DurationDays);

        config.NewConfig<Member, MemberToUpdateViewModel>()
            .Map(d => d.BuildingNumber, s => s.Address.BuildingNumber)
            .Map(d => d.Street, s => s.Address.Street)
            .Map(d => d.City, s => s.Address.City);
        config.NewConfig<CreateMemberViewModel, Address>()
            .Map(d => d.Street, s => s.Street.Trim())
            .Map(d => d.City, s => s.City.Trim());
        config.NewConfig<HealthRecordViewModel, HealthRecord>()
            .Ignore(d => d.Id, d => d.MemberId, d => d.Member, d => d.LastUpdate);
        config.NewConfig<CreateMemberViewModel, Member>()
            .Map(d => d.Name, s => s.Name.Trim())
            .Map(d => d.Address, s => s)
            .Map(d => d.HealthRecord, s => s.HealthRecordViewModel)
            .Ignore(d => d.Id, d => d.Photo, d => d.JoinDate, d => d.Bookings, d => d.Memberships);

        config.NewConfig<Trainer, TrainerViewModel>()
            .Map(d => d.Specialties, s => s.Specialty)
            .Map(d => d.BuildingNumber, s => s.Address.BuildingNumber)
            .Map(d => d.Street, s => s.Address.Street)
            .Map(d => d.City, s => s.Address.City);
        config.NewConfig<UpdateTrainerViewModel, Address>()
            .Map(d => d.Street, s => s.Street.Trim())
            .Map(d => d.City, s => s.City.Trim());
        config.NewConfig<CreateTrainerViewModel, Trainer>()
            .Map(d => d.Gender, s => s.Gender)
            .Map(d => d.DateOfBirth, s => s.DateOfBirth)
            .Map(d => d.Name, s => s.Name.Trim())
            .Map(d => d.Address, s => s)
            .Map(d => d.Specialty, s => s.Specialties)
            .Ignore(d => d.Id, d => d.HireDate, d => d.Sessions);
        config.NewConfig<UpdateTrainerViewModel, Trainer>()
            .IgnoreNonMapped(true)
            .Map(d => d.Specialty, s => s.Specialties)
            .Map(d => d.Email, s => s.Email)
            .Map(d => d.Phone, s => s.Phone);

        config.NewConfig<Session, SessionViewModel>()
            .Map(d => d.StartDate, s => LocalTime(s.StartDate))
            .Map(d => d.EndDate, s => LocalTime(s.EndDate))
            .Map(d => d.TrainerName, s => s.Trainer.Name)
            .Map(d => d.CategoryName, s => s.Category.CategoryName)
            .Ignore(d => d.AvailableSlots);
        config.NewConfig<Session, UpdateSessionViewModel>()
            .Map(d => d.StartDate, s => LocalTime(s.StartDate))
            .Map(d => d.EndDate, s => LocalTime(s.EndDate));
        config.NewConfig<CreateSessionViewModel, Session>()
            .Map(d => d.StartDate, s => UtcTime(s.StartDate))
            .Map(d => d.EndDate, s => UtcTime(s.EndDate))
            .Ignore(d => d.Id, d => d.Trainer, d => d.Category, d => d.Bookings);
        config.NewConfig<UpdateSessionViewModel, Session>()
            .Map(d => d.StartDate, s => UtcTime(s.StartDate))
            .Map(d => d.EndDate, s => UtcTime(s.EndDate))
            .Ignore(d => d.Id, d => d.Trainer, d => d.Category, d => d.Bookings, d => d.CategoryId, d => d.Capacity);

        config.Compile();
        return config;
    }

    private static DateTime LocalTime(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(utc, SessionViewModel.GymTimeZone);

    private static DateTime UtcTime(DateTime local) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), SessionViewModel.GymTimeZone);
}
