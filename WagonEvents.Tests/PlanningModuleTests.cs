using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Helpers;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;
using WagonEvents.Data.Services;

namespace WagonEvents.Tests;

public class PlanningModuleTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        return new AppDbContext(options);
    }

    private static PlanningOperationsService Operations(AppDbContext context) =>
        new(context, new WagonAvailabilityService(context));

    [Fact]
    public void DateGeneration_SingleDate_GeneratesOneDate()
    {
        var date = new DateTime(2026, 5, 29);
        var result = new MovementDateGenerationService().GenerateDates(new MovementDateGenerationRequestDto
        {
            ProgramType = "SingleDate",
            SingleDate = date
        });

        Assert.Equal(new[] { date }, result);
    }

    [Fact]
    public void DateGeneration_DateRange_GeneratesEveryDate()
    {
        var result = new MovementDateGenerationService().GenerateDates(new MovementDateGenerationRequestDto
        {
            ProgramType = "DateRange",
            StartDate = new DateTime(2026, 5, 1),
            EndDate = new DateTime(2026, 5, 3)
        });

        Assert.Equal(3, result.Count);
        Assert.Equal(new DateTime(2026, 5, 2), result[1]);
    }

    [Fact]
    public void DateGeneration_DailyRecurrence_GeneratesEveryDate()
    {
        var result = new MovementDateGenerationService().GenerateDates(new MovementDateGenerationRequestDto
        {
            ProgramType = "DailyRecurrence",
            StartDate = new DateTime(2026, 5, 1),
            EndDate = new DateTime(2026, 5, 4)
        });

        Assert.Equal(4, result.Count);
    }

    [Fact]
    public void DateGeneration_EveryNDays_GeneratesCorrectDates()
    {
        var result = new MovementDateGenerationService().GenerateDates(new MovementDateGenerationRequestDto
        {
            ProgramType = "EveryNDays",
            StartDate = new DateTime(2026, 5, 1),
            EndDate = new DateTime(2026, 5, 7),
            IntervalDays = 2
        });

        Assert.Equal(new[] { new DateTime(2026, 5, 1), new DateTime(2026, 5, 3), new DateTime(2026, 5, 5), new DateTime(2026, 5, 7) }, result);
    }

    [Fact]
    public void DateGeneration_SpecificWeekDays_GeneratesOnlySelectedWeekdays()
    {
        var result = new MovementDateGenerationService().GenerateDates(new MovementDateGenerationRequestDto
        {
            ProgramType = "SpecificWeekDays",
            StartDate = new DateTime(2026, 6, 1),
            EndDate = new DateTime(2026, 6, 7),
            SelectedWeekDays = "Monday,Wednesday"
        });

        Assert.All(result, x => Assert.Contains(x.DayOfWeek, new[] { DayOfWeek.Monday, DayOfWeek.Wednesday }));
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void DateGeneration_SelectedDates_RemovesDuplicates()
    {
        var date = new DateTime(2026, 5, 29);
        var result = new MovementDateGenerationService().GenerateDates(new MovementDateGenerationRequestDto
        {
            ProgramType = "SelectedDates",
            SelectedDates = new[] { date, date, date.AddDays(1) }
        });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void DateGeneration_ExcludedDates_AreRemoved()
    {
        var result = new MovementDateGenerationService().GenerateDates(new MovementDateGenerationRequestDto
        {
            ProgramType = "EveryNDays",
            StartDate = new DateTime(2026, 5, 1),
            EndDate = new DateTime(2026, 5, 7),
            IntervalDays = 2,
            ExcludedDates = new[] { new DateTime(2026, 5, 3) }
        });

        Assert.DoesNotContain(new DateTime(2026, 5, 3), result);
    }

    [Fact]
    public async Task DateGeneration_RoundTripLegs_UseDayOffsetsWhenGeneratingCatchUpPlans()
    {
        await using var context = CreateContext();
        var baseDate = new DateTime(2026, 5, 29);
        context.MovementPrograms.Add(new MovementProgram
        {
            Id = 1,
            Title = "رفت و برگشت",
            ProgramType = "RoundTrip",
            StartDate = baseDate,
            ProgramStatus = "فعال",
            CreatedAt = DateTime.UtcNow,
            Legs =
            {
                new MovementProgramLeg
                {
                    Id = 1, SequenceNo = 1, TrainNumber = "100", RouteId = 1, RouteCode = 10,
                    FromStationId = 1, ToStationId = 2, FromStationSnapshot = "تهران", ToStationSnapshot = "مشهد",
                    DistanceKm = 900, DepartureDayOffset = 0, DepartureTime = TimeSpan.FromHours(8),
                    ArrivalDayOffset = 1, ArrivalTime = TimeSpan.FromHours(7), MovementStatusType = "فعال"
                }
            },
            Wagons = { new MovementProgramWagon { WagonId = 1, WagonNumberSnapshot = "901", IsActive = true } }
        });
        await context.SaveChangesAsync();

        await new PlanningService(context).GenerateCatchUpPlansAsync(baseDate);
        var plan = await context.MovementPlans.SingleAsync();

        Assert.Equal(baseDate, plan.DepartureDate);
        Assert.Equal(baseDate.AddDays(1), plan.ArrivalDate);
    }

    [Fact]
    public async Task RailwayRequest_RequiresDateTrainRouteAndWagonCount()
    {
        await using var context = CreateContext();
        var service = new PlanningService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveRailwayMovementRequestAsync(new RailwayMovementRequest()));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveRailwayMovementRequestAsync(new RailwayMovementRequest
        {
            RequestDate = DateTime.Today,
            TrainNumber = "100",
            RequiredWagonCount = 1
        }));
    }

    [Fact]
    public async Task RouteLookup_ContainsOriginDestinationAndDistanceForAutoFill()
    {
        await using var context = CreateContext();
        context.Stations.AddRange(
            new Station { Id = 1, Title = "تهران", IsActive = true },
            new Station { Id = 2, Title = "مشهد", IsActive = true });
        context.Routes.Add(new Route { Id = 1, RouteCode = 100, FromStationId = 1, ToStationId = 2, DistanceKm = 900, IsActive = true });
        await context.SaveChangesAsync();

        var routes = await new MasterDataService(context).GetActiveRoutesAsync();
        var route = routes.Single(x => x.Id == 1);

        Assert.Equal(1, route.FromStationId);
        Assert.Equal(2, route.ToStationId);
        Assert.Equal(900, route.DistanceKm);
    }

    [Fact]
    public async Task Allocation_RequiresWagon()
    {
        await using var context = CreateContext();
        var result = await Operations(context).SaveAllocationAsync(new FleetAllocation(), DateTime.Today);

        Assert.False(result.IsSuccess);
        Assert.Contains("واگن", result.ErrorMessage);
    }

    [Fact]
    public async Task Allocation_ReserveAndReplacement_Work()
    {
        await using var context = CreateContext();
        context.Wagons.AddRange(new Wagon { Id = 1, WagonNumber = "901", IsActive = true }, new Wagon { Id = 2, WagonNumber = "902", IsActive = true });
        await context.SaveChangesAsync();

        var reserve = await Operations(context).SaveAllocationAsync(new FleetAllocation { WagonId = 1, WagonNumberSnapshot = "901", IsReserve = true }, DateTime.Today);
        var replacement = await Operations(context).SaveAllocationAsync(new FleetAllocation { WagonId = 2, WagonNumberSnapshot = "902", IsReplacement = true }, DateTime.Today);

        Assert.True(reserve.IsSuccess);
        Assert.Equal("رزرو", reserve.Data!.AllocationType);
        Assert.True(replacement.IsSuccess);
        Assert.Equal("جایگزین", replacement.Data!.AllocationType);
    }

    [Theory]
    [InlineData("Stop")]
    [InlineData("Maintenance")]
    [InlineData("OutgoingRental")]
    [InlineData("MovementPlan")]
    public async Task Allocation_UnavailableWagon_CannotBeAllocated(string conflict)
    {
        await using var context = CreateContext();
        var date = new DateTime(2026, 5, 29);
        context.Wagons.Add(new Wagon { Id = 1, WagonNumber = "901", IsActive = true });
        AddConflict(context, conflict, date);
        await context.SaveChangesAsync();

        var result = await Operations(context).SaveAllocationAsync(new FleetAllocation { WagonId = 1, WagonNumberSnapshot = "901" }, date);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task Allocation_IncomingRentedWagon_CanBeAllocatedDuringRentalPeriod()
    {
        await using var context = CreateContext();
        var date = new DateTime(2026, 5, 29);
        context.Wagons.Add(new Wagon { Id = 1, WagonNumber = "901", IsActive = true });
        AddRental(context, "In", date);
        await context.SaveChangesAsync();

        var result = await Operations(context).SaveAllocationAsync(new FleetAllocation { WagonId = 1, WagonNumberSnapshot = "901" }, date);

        Assert.True(result.IsSuccess, result.ErrorMessage);
    }

    [Fact]
    public async Task Rental_OwnerAndRenterCannotBeSame()
    {
        await using var context = CreateContext();
        var result = await Operations(context).SaveRentalPlanAsync(new WagonRentalPlan
        {
            WagonId = 1,
            WagonNumberSnapshot = "901",
            RentalDirection = "In",
            RentalTypeId = 1,
            RentalTypeSnapshot = "اجاره دریافتی",
            OwnerCompanyId = 1,
            RenterCompanyId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today
        });

        Assert.False(result.IsSuccess);
    }

    [Theory]
    [InlineData("In", "مالک بیرونی", "نورالرضا", "اجاره دریافتی توسط نورالرضا")]
    [InlineData("Out", "نورالرضا", "شرکت بیرونی", "اجاره واگذاری توسط نورالرضا")]
    public async Task Rental_ConversionCreatesActiveRentalEventAndPreventsDuplicate(string direction, string owner, string renter, string description)
    {
        await using var context = CreateContext();
        var plan = AddConvertibleRental(context, direction, owner, renter);
        await context.SaveChangesAsync();

        var service = Operations(context);
        var first = await service.ConvertRentalPlanToEventAsync(plan.Id);
        var second = await service.ConvertRentalPlanToEventAsync(plan.Id);

        Assert.True(first.IsSuccess, first.ErrorMessage);
        Assert.Equal("Active", first.Data!.Status);
        Assert.Equal("اجاره", first.Data.StatusSub1);
        Assert.Contains(description, first.Data.Description);
        Assert.False(second.IsSuccess);
    }

    [Fact]
    public async Task Maintenance_ActivePlanMakesWagonUnavailableAndConvertsToStopEvent()
    {
        await using var context = CreateContext();
        var date = new DateTime(2026, 5, 29);
        context.Wagons.Add(new Wagon { Id = 1, WagonNumber = "901", IsActive = true });
        var saved = await Operations(context).SaveMaintenancePlanAsync(new WagonMaintenancePlan
        {
            WagonId = 1,
            WagonNumberSnapshot = "901",
            MaintenanceType = "برنامه‌ای",
            StatusSub1 = "فنی",
            StatusSub2 = "برنامه‌ای",
            StatusSub3 = "ترمز",
            StartDate = date,
            EndDate = date,
            MaintenanceStatus = "برنامه‌ریزی‌شده"
        });

        var availability = await new WagonAvailabilityService(context).GetAvailabilityAsync(1, date);
        var converted = await Operations(context).ConvertMaintenancePlanToStopEventAsync(saved.Data!.Id);

        Assert.False(availability.IsAvailable);
        Assert.Equal("در تعمیرات", availability.Status);
        Assert.True(converted.IsSuccess, converted.ErrorMessage);
        Assert.Equal("Stop", converted.Data!.Status);
        Assert.Null(converted.Data.RouteCode);
        Assert.True(string.IsNullOrWhiteSpace(converted.Data.FromStation));
        Assert.True(string.IsNullOrWhiteSpace(converted.Data.ToStation));
        Assert.Equal(0, converted.Data.DistanceKm);
    }

    [Fact]
    public async Task Detachment_CanRegisterCreateStopEventAndReplacementException()
    {
        await using var context = CreateContext();
        var date = new DateTime(2026, 5, 29);
        context.Wagons.AddRange(new Wagon { Id = 1, WagonNumber = "901", IsActive = true }, new Wagon { Id = 2, WagonNumber = "902", IsActive = true });
        context.MovementPlans.Add(new MovementPlan
        {
            Id = 1, PlanDate = date, WagonId = 1, WagonNumberSnapshot = "901", TrainNumber = "100",
            RouteId = 1, RouteCode = 10, FromStationId = 1, ToStationId = 2, FromStationSnapshot = "تهران",
            ToStationSnapshot = "مشهد", DistanceKm = 900, DepartureDate = date, DepartureTime = TimeSpan.FromHours(8),
            MovementStatusType = "فعال", PlanStatus = "تأیید شده", CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var result = await Operations(context).RegisterDetachmentAsync(new WagonDetachment
        {
            MovementPlanId = 1,
            WagonId = 1,
            WagonNumberSnapshot = "901",
            DetachDate = date,
            DetachReason = "خرابی",
            ReplacementWagonId = 2,
            ReplacementWagonNumberSnapshot = "902"
        }, createStopEvent: true);

        Assert.True(result.IsSuccess, result.ErrorMessage);
        Assert.NotNull(result.Data!.CreatedStopEventId);
        Assert.True(await context.MovementPlanExceptions.AnyAsync(x => x.MovementPlanId == 1 && x.ExceptionType == "جایگزینی واگن"));
    }

    [Fact]
    public async Task Detachment_ReplacementWagonMustBeAvailable()
    {
        await using var context = CreateContext();
        var date = new DateTime(2026, 5, 29);
        context.Wagons.AddRange(new Wagon { Id = 1, WagonNumber = "901", IsActive = true }, new Wagon { Id = 2, WagonNumber = "902", IsActive = true });
        context.WagonEvents.Add(new WagonEvent { EventDate = date, WagonId = 2, WagonNumber = "902", Status = "Stop", StatusSub1 = "فنی", StatusSub2 = "برنامه‌ای", StatusSub3 = "ترمز", CompanyContractorRole = "تعمیرات", CreatedAt = DateTime.UtcNow });
        await context.SaveChangesAsync();

        var result = await Operations(context).RegisterDetachmentAsync(new WagonDetachment
        {
            WagonId = 1,
            WagonNumberSnapshot = "901",
            DetachDate = date,
            DetachReason = "خرابی",
            ReplacementWagonId = 2,
            ReplacementWagonNumberSnapshot = "902"
        }, createStopEvent: false);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task Conversion_ConfirmedMovementPlanConverts_UnconfirmedCancelledAndConvertedDoNot()
    {
        await using var context = CreateContext();
        var date = new DateTime(2026, 5, 29);
        context.MovementPlans.AddRange(
            CreatePlan(1, date, confirmed: true, status: "تأیید شده"),
            CreatePlan(2, date, confirmed: false, status: "پیشنهادی"),
            CreatePlan(3, date, confirmed: true, status: "لغو شده"));
        await context.SaveChangesAsync();

        var service = new PlanningService(context);
        var converted = await service.ConvertConfirmedMovementPlansAsync(new[] { 1, 2, 3 });
        var duplicate = await service.ConvertConfirmedMovementPlansAsync(new[] { 1 });

        Assert.Equal(1, converted);
        Assert.Equal(0, duplicate);
        Assert.Equal(1, await context.WagonEvents.CountAsync());
    }

    [Fact]
    public async Task Availability_PriorityAndPersianReason_AreReturned()
    {
        await using var context = CreateContext();
        var date = new DateTime(2026, 5, 29);
        context.Wagons.AddRange(
            new Wagon { Id = 1, WagonNumber = "901", IsActive = true },
            new Wagon { Id = 2, WagonNumber = "902", IsActive = true },
            new Wagon { Id = 3, WagonNumber = "903", IsActive = true },
            new Wagon { Id = 4, WagonNumber = "904", IsActive = true },
            new Wagon { Id = 5, WagonNumber = "905", IsActive = true },
            new Wagon { Id = 6, WagonNumber = "906", IsActive = true },
            new Wagon { Id = 7, WagonNumber = "907", IsActive = true });
        context.WagonEvents.Add(new WagonEvent { EventDate = date, WagonId = 1, WagonNumber = "901", Status = "Stop", StatusSub1 = "فنی", StatusSub2 = "برنامه‌ای", StatusSub3 = "ترمز", CompanyContractorRole = "تعمیرات", CreatedAt = DateTime.UtcNow });
        context.WagonMaintenancePlans.Add(new WagonMaintenancePlan { WagonId = 2, WagonNumberSnapshot = "902", MaintenanceType = "برنامه‌ای", StatusSub1 = "فنی", StatusSub2 = "برنامه‌ای", StatusSub3 = "ترمز", StartDate = date, EndDate = date, MaintenanceStatus = "برنامه‌ریزی‌شده", CreatedAt = DateTime.UtcNow });
        AddRental(context, "Out", date, 3);
        context.MovementPlans.Add(CreatePlan(4, date, wagonId: 4, allocationType: "اصلی"));
        context.MovementPlans.Add(CreatePlan(5, date, wagonId: 5, allocationType: "رزرو"));
        AddRental(context, "In", date, 6);
        await context.SaveChangesAsync();

        var service = new WagonAvailabilityService(context);

        Assert.Equal("متوقف", (await service.GetAvailabilityAsync(1, date)).Status);
        Assert.Equal("در تعمیرات", (await service.GetAvailabilityAsync(2, date)).Status);
        Assert.Equal("اجاره واگذاری", (await service.GetAvailabilityAsync(3, date)).Status);
        Assert.Equal("تخصیص‌یافته به برنامه دیگر", (await service.GetAvailabilityAsync(4, date)).Status);
        Assert.Equal("رزرو برنامه دیگر", (await service.GetAvailabilityAsync(5, date)).Status);
        Assert.Equal("اجاره دریافتی قابل استفاده", (await service.GetAvailabilityAsync(6, date)).Status);
        var available = await service.GetAvailabilityAsync(7, date);
        Assert.Equal("آماده تخصیص", available.Status);
        Assert.Contains("واگن", available.Reason);
    }

    [Fact]
    public void PersianDate_InvalidJalaliDate_IsRejected()
    {
        Assert.False(PersianDateHelper.TryParsePersianDate("1404/12/30", out _));
        Assert.True(PersianDateHelper.TryParsePersianDate("۱۴۰۴/۰۹/۲۸", out _));
        Assert.True(PersianDateHelper.TryParsePersianDate("١٤٠٤/٠٩/٢٨", out _));
    }

    private static void AddConflict(AppDbContext context, string conflict, DateTime date)
    {
        switch (conflict)
        {
            case "Stop":
                context.WagonEvents.Add(new WagonEvent { EventDate = date, WagonId = 1, WagonNumber = "901", Status = "Stop", StatusSub1 = "فنی", StatusSub2 = "برنامه‌ای", StatusSub3 = "ترمز", CompanyContractorRole = "تعمیرات", CreatedAt = DateTime.UtcNow });
                break;
            case "Maintenance":
                context.WagonMaintenancePlans.Add(new WagonMaintenancePlan { WagonId = 1, WagonNumberSnapshot = "901", MaintenanceType = "برنامه‌ای", StatusSub1 = "فنی", StatusSub2 = "برنامه‌ای", StatusSub3 = "ترمز", StartDate = date, EndDate = date, MaintenanceStatus = "برنامه‌ریزی‌شده", CreatedAt = DateTime.UtcNow });
                break;
            case "OutgoingRental":
                AddRental(context, "Out", date);
                break;
            case "MovementPlan":
                context.MovementPlans.Add(CreatePlan(1, date));
                break;
        }
    }

    private static void AddRental(AppDbContext context, string direction, DateTime date, int wagonId = 1)
    {
        context.WagonRentalPlans.Add(new WagonRentalPlan
        {
            WagonId = wagonId,
            WagonNumberSnapshot = $"90{wagonId}",
            RentalDirection = direction,
            RentalTypeSnapshot = direction == "In" ? "اجاره دریافتی" : "اجاره واگذاری",
            StartDate = date.AddDays(-1),
            EndDate = date.AddDays(1),
            RentalStatus = "تأیید شده",
            CreatedAt = DateTime.UtcNow
        });
    }

    private static WagonRentalPlan AddConvertibleRental(AppDbContext context, string direction, string owner, string renter)
    {
        var plan = new WagonRentalPlan
        {
            RentalDirection = direction,
            RentalTypeId = 1,
            RentalTypeSnapshot = direction == "In" ? "اجاره دریافتی" : "اجاره واگذاری",
            WagonId = 1,
            WagonNumberSnapshot = "901",
            OwnerCompanySnapshot = owner,
            RenterCompanySnapshot = renter,
            StartDate = new DateTime(2026, 5, 29),
            EndDate = new DateTime(2026, 5, 30),
            RouteId = 1,
            RouteCode = 10,
            FromStationId = 1,
            ToStationId = 2,
            FromStationSnapshot = "تهران",
            ToStationSnapshot = "مشهد",
            DistanceKm = 900,
            RentalStatus = "تأیید شده",
            CreatedAt = DateTime.UtcNow
        };
        context.WagonRentalPlans.Add(plan);
        return plan;
    }

    private static MovementPlan CreatePlan(
        int id,
        DateTime date,
        bool confirmed = false,
        string status = "پیشنهادی",
        int wagonId = 1,
        string allocationType = "اصلی") => new()
    {
        Id = id,
        PlanDate = date,
        WagonId = wagonId,
        WagonNumberSnapshot = $"90{wagonId}",
        TrainNumber = "100",
        RouteId = 1,
        RouteCode = 10,
        FromStationId = 1,
        ToStationId = 2,
        FromStationSnapshot = "تهران",
        ToStationSnapshot = "مشهد",
        DistanceKm = 900,
        DepartureDate = date,
        DepartureTime = TimeSpan.FromHours(8),
        MovementStatusType = "فعال",
        AllocationType = allocationType,
        PlanStatus = status,
        IsConfirmed = confirmed,
        CreatedAt = DateTime.UtcNow
    };
}
