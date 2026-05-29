using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Helpers;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;
using WagonEvents.Data.Services;

namespace WagonEvents.Tests;

public class SampleDataServiceTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task HasSampleData1404Async_WhenNoDataExists_ReturnsFalse()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var result = await service.HasSampleData1404Async();

        Assert.False(result);
    }

    [Fact]
    public async Task CreateSampleData1404Async_CreatesSampleDataRunsRecord()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var result = await service.CreateSampleData1404Async("test");

        Assert.True(result.IsSuccess, result.ErrorMessage);
        Assert.True(await context.SampleDataRuns.AnyAsync(x => x.SeedKey == SampleDataService.SeedKey1404));
    }

    [Fact]
    public async Task CreateSampleData1404Async_CreatesMasterData()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var createResult = await service.CreateSampleData1404Async("test");
        Assert.True(createResult.IsSuccess, createResult.ErrorMessage);

        Assert.True(await context.WagonTypes.CountAsync() >= 5);
        Assert.True(await context.Wagons.CountAsync() >= 30);
        Assert.True(await context.Stations.CountAsync() >= 10);
        Assert.True(await context.Routes.CountAsync() >= 8);
        Assert.True(await context.Contractors.CountAsync() >= 7);
        Assert.True(await context.CompanyRoles.CountAsync() >= 2);
        Assert.True(await context.ExactLocations.CountAsync() >= 7);
        Assert.True(await context.StatusLevel3.CountAsync() >= 25);
    }

    [Fact]
    public async Task CreateSampleData1404Async_CreatesAtLeast120Events()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var createResult = await service.CreateSampleData1404Async("test");
        Assert.True(createResult.IsSuccess, createResult.ErrorMessage);

        Assert.True(await context.WagonEvents.CountAsync() >= 120);
    }

    [Fact]
    public async Task CreateSampleData1404Async_CreatesNewPlanningModuleData()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var createResult = await service.CreateSampleData1404Async("test");
        Assert.True(createResult.IsSuccess, createResult.ErrorMessage);

        Assert.True(await context.RailwayMovementRequests.CountAsync() >= 24);
        Assert.True(await context.MovementPrograms.CountAsync() >= 7);
        Assert.True(await context.MovementProgramLegs.CountAsync() >= 8);
        Assert.True(await context.MovementPlans.CountAsync() >= 80);
        Assert.True(await context.FleetAllocations.CountAsync() >= 18);
        Assert.True(await context.WagonRentalPlans.CountAsync(x => x.RentalDirection == "In") >= 5);
        Assert.True(await context.WagonRentalPlans.CountAsync(x => x.RentalDirection == "Out") >= 5);
        Assert.True(await context.WagonMaintenancePlans.CountAsync() >= 15);
        Assert.True(await context.WagonDetachments.CountAsync() >= 10);
    }

    [Fact]
    public async Task CreateSampleData1404Async_CoversAllJalaliMonthsInEventsAndPlans()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var createResult = await service.CreateSampleData1404Async("test");
        Assert.True(createResult.IsSuccess, createResult.ErrorMessage);

        var eventMonths = (await context.WagonEvents.ToListAsync())
            .Select(x => PersianDateHelper.GetPersianMonth(x.EventDate))
            .Distinct()
            .OrderBy(x => x)
            .ToList();
        var planMonths = (await context.MovementPlans.ToListAsync())
            .Select(x => PersianDateHelper.GetPersianMonth(x.PlanDate))
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        Assert.Equal(Enumerable.Range(1, 12), eventMonths);
        Assert.Equal(Enumerable.Range(1, 12), planMonths);
    }

    [Fact]
    public async Task StopEvents_HaveNoRouteDataAndDistanceIsZero()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var createResult = await service.CreateSampleData1404Async("test");
        Assert.True(createResult.IsSuccess, createResult.ErrorMessage);
        var stopEvents = await context.WagonEvents.Where(x => x.Status == "Stop").ToListAsync();

        Assert.NotEmpty(stopEvents);
        Assert.All(stopEvents, e =>
        {
            Assert.Null(e.RouteCode);
            Assert.True(string.IsNullOrWhiteSpace(e.FromStation));
            Assert.True(string.IsNullOrWhiteSpace(e.ToStation));
            Assert.Equal(0, e.DistanceKm);
        });
    }

    [Fact]
    public async Task ActiveEvents_HaveRouteDataAndPositiveDistance()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var createResult = await service.CreateSampleData1404Async("test");
        Assert.True(createResult.IsSuccess, createResult.ErrorMessage);
        var activeEvents = await context.WagonEvents.Where(x => x.Status == "Active").ToListAsync();

        Assert.NotEmpty(activeEvents);
        Assert.All(activeEvents, e =>
        {
            Assert.NotNull(e.RouteCode);
            Assert.False(string.IsNullOrWhiteSpace(e.FromStation));
            Assert.False(string.IsNullOrWhiteSpace(e.ToStation));
            Assert.True(e.DistanceKm > 0);
        });
    }

    [Fact]
    public async Task RentalEvents_HaveRouteDataAndPositiveDistance()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var createResult = await service.CreateSampleData1404Async("test");
        Assert.True(createResult.IsSuccess, createResult.ErrorMessage);
        var rentalEvents = await context.WagonEvents.Where(x => x.StatusSub1 == "اجاره" || x.StatusSub2 == "اجاره" || x.StatusSub3 == "اجاره").ToListAsync();

        Assert.NotEmpty(rentalEvents);
        Assert.All(rentalEvents, e =>
        {
            Assert.NotNull(e.RouteCode);
            Assert.False(string.IsNullOrWhiteSpace(e.FromStation));
            Assert.False(string.IsNullOrWhiteSpace(e.ToStation));
            Assert.True(e.DistanceKm > 0);
        });
    }

    [Fact]
    public async Task CreateSampleData1404Async_WhenRunTwice_DoesNotDuplicateEvents()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var first = await service.CreateSampleData1404Async("test");
        var firstCount = await context.WagonEvents.CountAsync();
        var second = await service.CreateSampleData1404Async("test");
        var secondCount = await context.WagonEvents.CountAsync();

        Assert.True(first.IsSuccess);
        Assert.False(second.IsSuccess);
        Assert.Equal(firstCount, secondCount);
    }

    [Fact]
    public async Task CreateSampleData1404Async_WhenPartialDataExists_DoesNotCreateDuplicates()
    {
        await using var context = CreateContext();
        context.WagonEvents.Add(new WagonEvent
        {
            EventDate = PersianDateHelper.FromPersianDate("1404/01/01"),
            WagonNumber = "901",
            Status = "Stop",
            StatusSub1 = "فنی",
            StatusSub2 = "برنامه‌ای",
            StatusSub3 = "سالیانه",
            CompanyContractorRole = "تعمیرات",
            DistanceKm = 0,
            CreatedBy = "sample-data",
            CreatedAt = DateTime.UtcNow,
            Description = "دیتای نمونه سال ۱۴۰۴"
        });
        await context.SaveChangesAsync();

        var service = new SampleDataService(context);
        var result = await service.CreateSampleData1404Async("test");

        Assert.False(result.IsSuccess);
        Assert.Equal(1, await context.WagonEvents.CountAsync());
    }

    [Theory]
    [InlineData("RailwayMovementRequests")]
    [InlineData("MovementPrograms")]
    [InlineData("MovementPlans")]
    [InlineData("WagonRentalPlans")]
    [InlineData("WagonMaintenancePlans")]
    [InlineData("WagonDetachments")]
    public async Task CreateSampleData1404Async_WhenPartialPlanningDataExists_DoesNotCreateDuplicates(string table)
    {
        await using var context = CreateContext();
        switch (table)
        {
            case "RailwayMovementRequests":
                context.RailwayMovementRequests.Add(new RailwayMovementRequest
                {
                    RequestDate = PersianDateHelper.FromPersianDate("1404/01/01"),
                    TrainNumber = "366",
                    RouteId = 1,
                    RouteCode = 337,
                    FromStationId = 1,
                    ToStationId = 2,
                    FromStationSnapshot = "تهران",
                    ToStationSnapshot = "مشهد",
                    DistanceKm = 926,
                    DepartureTime = TimeSpan.FromHours(8),
                    RequiredWagonCount = 5,
                    RequestType = "عادی",
                    RequestStatus = "دریافت شده",
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "sample-data"
                });
                break;
            case "MovementPrograms":
                context.MovementPrograms.Add(new MovementProgram { Title = "sample", ProgramType = "SingleDate", ProgramStatus = "پیشنهادی", CreatedAt = DateTime.UtcNow, CreatedBy = "sample-data" });
                break;
            case "MovementPlans":
                context.MovementPlans.Add(new MovementPlan
                {
                    PlanDate = PersianDateHelper.FromPersianDate("1404/01/01"),
                    WagonId = 1,
                    WagonNumberSnapshot = "901",
                    TrainNumber = "366",
                    RouteId = 1,
                    RouteCode = 337,
                    FromStationId = 1,
                    ToStationId = 2,
                    FromStationSnapshot = "تهران",
                    ToStationSnapshot = "مشهد",
                    DistanceKm = 926,
                    DepartureDate = PersianDateHelper.FromPersianDate("1404/01/01"),
                    DepartureTime = TimeSpan.FromHours(8),
                    MovementStatusType = "فعال",
                    PlanStatus = "پیشنهادی",
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "sample-data"
                });
                break;
            case "WagonRentalPlans":
                context.WagonRentalPlans.Add(new WagonRentalPlan { RentalDirection = "In", RentalTypeSnapshot = "اجاره دریافتی", WagonNumberSnapshot = "901", StartDate = PersianDateHelper.FromPersianDate("1404/01/01"), EndDate = PersianDateHelper.FromPersianDate("1404/01/02"), RentalStatus = "پیشنهادی", CreatedAt = DateTime.UtcNow, CreatedBy = "sample-data" });
                break;
            case "WagonMaintenancePlans":
                context.WagonMaintenancePlans.Add(new WagonMaintenancePlan { WagonId = 1, WagonNumberSnapshot = "901", MaintenanceType = "برنامه‌ای", StatusSub1 = "فنی", StatusSub2 = "برنامه‌ای", StatusSub3 = "ترمز", StartDate = PersianDateHelper.FromPersianDate("1404/01/01"), EndDate = PersianDateHelper.FromPersianDate("1404/01/02"), MaintenanceStatus = "برنامه‌ریزی‌شده", CreatedAt = DateTime.UtcNow, CreatedBy = "sample-data" });
                break;
            case "WagonDetachments":
                context.WagonDetachments.Add(new WagonDetachment { WagonId = 1, WagonNumberSnapshot = "901", DetachDate = PersianDateHelper.FromPersianDate("1404/01/01"), DetachReason = "توقف فنی", CreatedAt = DateTime.UtcNow, CreatedBy = "sample-data" });
                break;
        }
        await context.SaveChangesAsync();

        var result = await new SampleDataService(context).CreateSampleData1404Async("test");

        Assert.False(result.IsSuccess);
        Assert.Contains("بخشی از دیتای نمونه", result.ErrorMessage);
        Assert.Equal(0, await context.SampleDataRuns.CountAsync());
    }

    [Fact]
    public async Task AllSampleEventDates_AreWithinJalaliYear1404()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var createResult = await service.CreateSampleData1404Async("test");
        Assert.True(createResult.IsSuccess, createResult.ErrorMessage);
        var events = await context.WagonEvents.ToListAsync();

        Assert.All(events, e => Assert.Equal(1404, PersianDateHelper.GetPersianYear(e.EventDate)));
    }

    [Fact]
    public async Task AllPlanningSampleDates_AreWithinJalaliYear1404()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var createResult = await service.CreateSampleData1404Async("test");
        Assert.True(createResult.IsSuccess, createResult.ErrorMessage);

        Assert.All(await context.RailwayMovementRequests.ToListAsync(), x => Assert.Equal(1404, PersianDateHelper.GetPersianYear(x.RequestDate)));
        Assert.All(await context.MovementPlans.ToListAsync(), x => Assert.Equal(1404, PersianDateHelper.GetPersianYear(x.PlanDate)));
        Assert.All(await context.WagonRentalPlans.ToListAsync(), x => Assert.Equal(1404, PersianDateHelper.GetPersianYear(x.StartDate)));
        Assert.All(await context.WagonMaintenancePlans.ToListAsync(), x => Assert.Equal(1404, PersianDateHelper.GetPersianYear(x.StartDate)));
        Assert.All(await context.WagonDetachments.ToListAsync(), x => Assert.Equal(1404, PersianDateHelper.GetPersianYear(x.DetachDate)));
    }

    [Fact]
    public async Task DashboardAndReports_CanReadSampleData()
    {
        await using var context = CreateContext();
        var service = new SampleDataService(context);

        var createResult = await service.CreateSampleData1404Async("test");
        Assert.True(createResult.IsSuccess, createResult.ErrorMessage);

        var dashboard = await new DashboardService(context).GetDashboardSummaryAsync(PersianDateHelper.FromPersianDate("1404/01/01"));
        var dailyReport = await new ReportService(context).GetDailyStatusReportAsync(new WagonEvents.Core.DTOs.Reports.DailyStatusReportFilterDto
        {
            DatePersian = "1404/01/01"
        });

        Assert.True(dashboard.TotalFleetWagons > 0);
        Assert.True(dashboard.WagonsWithTodayEvents > 0);
        Assert.True(dailyReport.IsSuccess);
        Assert.True(dailyReport.Data!.ActiveCount + dailyReport.Data.StopCount > 0);
    }
}
