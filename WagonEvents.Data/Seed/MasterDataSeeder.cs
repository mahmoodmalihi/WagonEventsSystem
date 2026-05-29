using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Seed;

public static class MasterDataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedSimpleAsync(context, context.WagonTypes, "Passenger", "Restaurant", "Diesel Generator");
        await SeedSimpleAsync(context, context.Contractors, "بهره بردار", "نوین صنعت", "نورالرضا", "ریل پرداز سیستم", "ریل پرداز نوآفرین", "تزئینات داخلی بینا", "رجا");
        await SeedSimpleAsync(context, context.CompanyRoles, "بهره بردار", "تعمیرات");
        await SeedSimpleAsync(context, context.ExactLocations, "تعمیرگاه", "پارکینگ", "پشت پانل", "کارخانجات رجا");
        await SeedStationsAsync(context);
        await SeedStatusHierarchyAsync(context);
    }

    private static async Task SeedSimpleAsync<T>(AppDbContext context, DbSet<T> set, params string[] titles)
        where T : MasterDataEntity, new()
    {
        foreach (var title in titles)
        {
            if (!await set.AnyAsync(x => x.Title == title))
                set.Add(new T { Title = title, CreatedAt = DateTime.UtcNow });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedStationsAsync(AppDbContext context)
    {
        foreach (var title in new[] { "تهران", "مشهد", "شیراز", "قم", "زنجان" })
        {
            if (!await context.Stations.AnyAsync(x => x.Title == title))
                context.Stations.Add(new Station { Title = title, CreatedAt = DateTime.UtcNow });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedStatusHierarchyAsync(AppDbContext context)
    {
        await AddStatusTreeAsync(context, "Stop", "فنی", "برنامه‌ای", "سانحه", "برقی", "ترمز");
        await AddStatusTreeAsync(context, "Stop", "غیر فنی", "غیر برنامه‌ای", "پروژه", "نقاشی", "چرخی", "ژنراتور");
        await AddStatusTreeAsync(context, "Active", "فعال", "فعال", "فعال");
        await AddStatusTreeAsync(context, "Active", "اجاره", "اجاره", "اجاره");

        var existingDetails = await context.StatusDetails.AsNoTracking().ToListAsync();
        foreach (var detail in existingDetails)
            await AddStatusTreeAsync(context, detail.Status, detail.MainDesc, detail.Status2, detail.DetailName);

        await context.SaveChangesAsync();
    }

    private static async Task AddStatusTreeAsync(AppDbContext context, string status, string level1Title, string level2Title, params string[] level3Titles)
    {
        var level1 = await context.StatusLevel1.FirstOrDefaultAsync(x => x.Status == status && x.Title == level1Title);
        if (level1 is null)
        {
            level1 = new StatusLevel1 { Status = status, Title = level1Title, CreatedAt = DateTime.UtcNow };
            context.StatusLevel1.Add(level1);
            await context.SaveChangesAsync();
        }

        var level2 = await context.StatusLevel2.FirstOrDefaultAsync(x => x.StatusLevel1Id == level1.Id && x.Title == level2Title);
        if (level2 is null)
        {
            level2 = new StatusLevel2 { StatusLevel1Id = level1.Id, Title = level2Title, CreatedAt = DateTime.UtcNow };
            context.StatusLevel2.Add(level2);
            await context.SaveChangesAsync();
        }

        foreach (var title in level3Titles)
        {
            var existsInDatabase = await context.StatusLevel3.AnyAsync(x => x.StatusLevel2Id == level2.Id && x.Title == title);
            var existsInCurrentContext = context.StatusLevel3.Local.Any(x => x.StatusLevel2Id == level2.Id && x.Title == title);
            if (!existsInDatabase && !existsInCurrentContext)
            {
                context.StatusLevel3.Add(new StatusLevel3 { StatusLevel2Id = level2.Id, Title = title, CreatedAt = DateTime.UtcNow });
                await context.SaveChangesAsync();
            }
        }
    }
}
