using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Seed;

/// <summary>
/// کلاس مقداردهی اولیه دیتابیس
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// مقداردهی اولیه تمام داده‌های پایه
    /// </summary>
    public static async Task SeedAsync(AppDbContext context)
    {
        await StatusDetailSeeder.SeedAsync(context);
        await MasterDataSeeder.SeedAsync(context);
        await PlanningDataSeeder.SeedAsync(context);
    }
}
