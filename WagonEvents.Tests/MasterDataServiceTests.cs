using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;
using WagonEvents.Data.Seed;
using WagonEvents.Data.Services;

namespace WagonEvents.Tests;

public class MasterDataServiceTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetActiveWagonTypes_ReturnsOnlyActiveItems()
    {
        await using var context = CreateContext();
        context.WagonTypes.AddRange(
            new WagonType { Title = "Passenger", IsActive = true },
            new WagonType { Title = "Inactive", IsActive = false });
        await context.SaveChangesAsync();

        var service = new MasterDataService(context);
        var result = await service.GetActiveWagonTypesAsync();

        Assert.Single(result);
        Assert.Equal("Passenger", result[0].Title);
    }

    [Fact]
    public async Task GetActiveContractors_ReturnsSeededContractors()
    {
        await using var context = CreateContext();
        await MasterDataSeeder.SeedAsync(context);

        var service = new MasterDataService(context);
        var result = await service.GetActiveContractorsAsync();

        Assert.Contains(result, x => x.Title == "نوین صنعت");
    }

    [Fact]
    public async Task GetStatusHierarchy_ReturnsDependentLevels()
    {
        await using var context = CreateContext();
        await MasterDataSeeder.SeedAsync(context);

        var service = new MasterDataService(context);
        var level1 = await service.GetStatusLevel1Async("Active");
        var active = level1.First(x => x.Title == "فعال");
        var level2 = await service.GetStatusLevel2Async(active.Id);
        var level3 = await service.GetStatusLevel3Async(level2.First().Id);

        Assert.Contains(level2, x => x.Title == "فعال");
        Assert.Contains(level3, x => x.Title == "فعال");
    }

    [Fact]
    public async Task GetRouteDetails_ReturnsStationTitles()
    {
        await using var context = CreateContext();
        var from = new Station { Title = "تهران" };
        var to = new Station { Title = "مشهد" };
        context.Stations.AddRange(from, to);
        await context.SaveChangesAsync();
        context.Routes.Add(new Route { Title = "100", RouteCode = 100, FromStationId = from.Id, ToStationId = to.Id, DistanceKm = 900 });
        await context.SaveChangesAsync();

        var service = new RouteService(context);
        var result = await service.GetByRouteCodeAsync(100);

        Assert.NotNull(result);
        Assert.Equal("تهران", result!.FromStationTitle);
        Assert.Equal("مشهد", result.ToStationTitle);
    }
}
