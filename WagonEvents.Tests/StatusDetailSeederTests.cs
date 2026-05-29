using Microsoft.EntityFrameworkCore;
using WagonEvents.Data.DbContexts;
using WagonEvents.Data.Seed;

namespace WagonEvents.Tests;

/// <summary>
/// تست‌های واحد برای جلوگیری از تکرار داده‌های اولیه StatusDetails
/// </summary>
public class StatusDetailSeederTests
{
    [Fact]
    public async Task SeedAsync_WhenCalledTwice_DoesNotDuplicateStatusDetails()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        await using var context = new AppDbContext(options);

        await StatusDetailSeeder.SeedAsync(context);
        var firstCount = await context.StatusDetails.CountAsync();

        await StatusDetailSeeder.SeedAsync(context);
        var secondCount = await context.StatusDetails.CountAsync();

        Assert.True(firstCount > 0);
        Assert.Equal(firstCount, secondCount);
    }
}
