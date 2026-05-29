using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;
using WagonEvents.Data.Services;

namespace WagonEvents.Tests;

public class MasterDataValidationTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task DuplicateCompanyRole_IsNotAllowed()
    {
        await using var context = CreateContext();
        context.CompanyRoles.Add(new CompanyRole { Title = "تعمیرات" });
        await context.SaveChangesAsync();

        var service = new MasterDataCrudService(context);
        var result = await service.CreateAsync("CompanyRoles", "تعمیرات");

        Assert.False(result.IsSuccess);
        Assert.Equal("این مقدار قبلاً ثبت شده است.", result.ErrorMessage);
    }

    [Fact]
    public async Task DuplicateRouteCode_IsNotAllowed()
    {
        await using var context = CreateContext();
        context.Routes.Add(new Route { Title = "10", RouteCode = 10, FromStationId = 1, ToStationId = 2, DistanceKm = 100 });
        await context.SaveChangesAsync();

        var service = new RouteService(context);
        var result = await service.ValidateRouteAsync(10, 1, 2, 120);

        Assert.False(result.IsSuccess);
        Assert.Equal("این مقدار قبلاً ثبت شده است.", result.ErrorMessage);
    }

    [Fact]
    public async Task Route_FromAndToStationsCannotBeSame()
    {
        await using var context = CreateContext();
        var service = new RouteService(context);

        var result = await service.ValidateRouteAsync(10, 1, 1, 120);

        Assert.False(result.IsSuccess);
        Assert.Equal("مبدأ و مقصد نمی‌توانند یکسان باشند.", result.ErrorMessage);
    }

    [Fact]
    public async Task Route_DistanceMustBeGreaterThanZero()
    {
        await using var context = CreateContext();
        var service = new RouteService(context);

        var result = await service.ValidateRouteAsync(10, 1, 2, 0);

        Assert.False(result.IsSuccess);
        Assert.Equal("مسافت کیلومتر باید بزرگتر از صفر باشد.", result.ErrorMessage);
    }
}
