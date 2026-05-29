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
}
