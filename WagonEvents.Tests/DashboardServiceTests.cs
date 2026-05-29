using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Helpers;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;
using WagonEvents.Data.Services;

namespace WagonEvents.Tests;

public class DashboardServiceTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task TotalFleetWagons_CountsActiveWagons()
    {
        await using var context = CreateContext();
        context.Wagons.AddRange(
            new Wagon { WagonNumber = "901", IsActive = true },
            new Wagon { WagonNumber = "902", IsActive = true },
            new Wagon { WagonNumber = "903", IsActive = false });
        await context.SaveChangesAsync();

        var result = await new DashboardService(context).GetDashboardSummaryAsync(DateTime.Today);

        Assert.Equal(2, result.TotalFleetWagons);
    }

    [Fact]
    public async Task ActiveToday_CountsDistinctActiveWagonsForSelectedDate()
    {
        await using var context = CreateContext();
        var date = PersianDateHelper.FromPersianDate("1404/01/15");
        AddEvent(context, date, 1, "901", "Active", "فعال", "فعال", "فعال", 337, 926);
        AddEvent(context, date, 1, "901", "Active", "فعال", "فعال", "فعال", 337, 926);
        AddEvent(context, date.AddDays(1), 2, "902", "Active", "فعال", "فعال", "فعال", 337, 926);
        await context.SaveChangesAsync();

        var result = await new DashboardService(context).GetDashboardSummaryAsync(date);

        Assert.Equal(1, result.ActiveToday);
    }

    [Fact]
    public async Task RentalToday_CountsRentalEventsCorrectly()
    {
        await using var context = CreateContext();
        var date = PersianDateHelper.FromPersianDate("1404/02/10");
        AddEvent(context, date, 1, "901", "Active", "اجاره", "اجاره", "اجاره", 337, 926);
        AddEvent(context, date, 2, "902", "Active", "فعال", "فعال", "فعال", 337, 926);
        await context.SaveChangesAsync();

        var result = await new DashboardService(context).GetDashboardSummaryAsync(date);

        Assert.Equal(1, result.RentalToday);
        Assert.Equal(1, result.ActiveToday);
    }

    [Fact]
    public async Task StoppedToday_CountsStoppedWagons()
    {
        await using var context = CreateContext();
        var date = PersianDateHelper.FromPersianDate("1404/03/10");
        AddEvent(context, date, 1, "901", "Stop", "فنی", "برنامه‌ای", "نقاشی", null, 0);
        AddEvent(context, date, 2, "902", "Stop", "غیر فنی", "غیر فنی", "ذخیره", null, 0);
        await context.SaveChangesAsync();

        var result = await new DashboardService(context).GetDashboardSummaryAsync(date);

        Assert.Equal(2, result.StoppedToday);
    }

    [Fact]
    public async Task TechnicalStopToday_CountsStopTechnical()
    {
        await using var context = CreateContext();
        var date = PersianDateHelper.FromPersianDate("1404/04/10");
        AddEvent(context, date, 1, "901", "Stop", "فنی", "برنامه‌ای", "نقاشی", null, 0);
        AddEvent(context, date, 2, "902", "Stop", "غیر فنی", "غیر فنی", "ذخیره", null, 0);
        await context.SaveChangesAsync();

        var result = await new DashboardService(context).GetDashboardSummaryAsync(date);

        Assert.Equal(1, result.TechnicalStopToday);
    }

    [Fact]
    public async Task NonTechnicalStopToday_CountsStopNonTechnical()
    {
        await using var context = CreateContext();
        var date = PersianDateHelper.FromPersianDate("1404/05/10");
        AddEvent(context, date, 1, "901", "Stop", "فنی", "برنامه‌ای", "نقاشی", null, 0);
        AddEvent(context, date, 2, "902", "Stop", "غیر فنی", "غیر فنی", "ذخیره", null, 0);
        await context.SaveChangesAsync();

        var result = await new DashboardService(context).GetDashboardSummaryAsync(date);

        Assert.Equal(1, result.NonTechnicalStopToday);
    }

    [Fact]
    public async Task WagonsWithoutTodayEvents_IsCalculatedCorrectly()
    {
        await using var context = CreateContext();
        var date = PersianDateHelper.FromPersianDate("1404/06/10");
        context.Wagons.AddRange(
            new Wagon { Id = 1, WagonNumber = "901", IsActive = true },
            new Wagon { Id = 2, WagonNumber = "902", IsActive = true },
            new Wagon { Id = 3, WagonNumber = "903", IsActive = true });
        AddEvent(context, date, 1, "901", "Active", "فعال", "فعال", "فعال", 337, 926);
        await context.SaveChangesAsync();

        var result = await new DashboardService(context).GetDashboardSummaryAsync(date);

        Assert.Equal(2, result.WagonsWithoutTodayEvents);
    }

    [Fact]
    public async Task TotalDistanceKmToday_SumsOnlyActiveAndRentalDistances()
    {
        await using var context = CreateContext();
        var date = PersianDateHelper.FromPersianDate("1404/07/10");
        AddEvent(context, date, 1, "901", "Active", "فعال", "فعال", "فعال", 337, 100);
        AddEvent(context, date, 2, "902", "Active", "اجاره", "اجاره", "اجاره", 337, 200);
        AddEvent(context, date, 3, "903", "Stop", "فنی", "برنامه‌ای", "نقاشی", null, 999);
        await context.SaveChangesAsync();

        var result = await new DashboardService(context).GetDashboardSummaryAsync(date);

        Assert.Equal(300, result.TotalDistanceKmToday);
    }

    [Fact]
    public async Task EmptyDate_ReturnsZeroEventValues()
    {
        await using var context = CreateContext();
        context.Wagons.Add(new Wagon { WagonNumber = "901", IsActive = true });
        await context.SaveChangesAsync();

        var result = await new DashboardService(context).GetDashboardSummaryAsync(PersianDateHelper.FromPersianDate("1404/08/10"));

        Assert.Equal(0, result.WagonsWithTodayEvents);
        Assert.Equal(0, result.ActiveToday);
        Assert.Equal(1, result.WagonsWithoutTodayEvents);
    }

    [Fact]
    public void PersianDashboardDate_IsConvertedCorrectly()
    {
        var gregorian = PersianDateHelper.FromPersianDate("1404/09/28");

        Assert.Equal("1404/09/28", PersianDateHelper.ToPersianDate(gregorian));
    }

    private static void AddEvent(
        AppDbContext context,
        DateTime date,
        int wagonId,
        string wagonNumber,
        string status,
        string statusSub1,
        string statusSub2,
        string statusSub3,
        int? routeCode,
        int distanceKm)
    {
        context.WagonEvents.Add(new WagonEvent
        {
            EventDate = date,
            WagonId = wagonId,
            WagonNumber = wagonNumber,
            Status = status,
            StatusSub1 = statusSub1,
            StatusSub2 = statusSub2,
            StatusSub3 = statusSub3,
            RouteCode = routeCode,
            DistanceKm = distanceKm,
            CompanyContractorRole = "بهره بردار",
            CreatedAt = DateTime.Now
        });
    }
}
