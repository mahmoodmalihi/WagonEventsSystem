using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Seed;

public static class PlanningDataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedNoorAlRezaAsync(context);
        await SeedRentalTypesAsync(context);
        await context.SaveChangesAsync();
    }

    private static async Task SeedNoorAlRezaAsync(AppDbContext context)
    {
        if (!await context.Contractors.AnyAsync(x => x.Title == "نورالرضا"))
            context.Contractors.Add(new Contractor { Title = "نورالرضا", CreatedAt = DateTime.UtcNow });

        var wagons = await context.Wagons.Where(x => x.OwnershipType == null || x.OwnerCompanySnapshot == null).ToListAsync();
        foreach (var wagon in wagons)
        {
            wagon.OwnershipType = "ملکی";
            wagon.OwnerCompanySnapshot = "نورالرضا";
        }
    }

    private static async Task SeedRentalTypesAsync(AppDbContext context)
    {
        var rows = new[]
        {
            ("اجاره دریافتی", "In"),
            ("اجاره واگذاری", "Out"),
            ("اجاره موردی دریافتی", "In"),
            ("اجاره موردی واگذاری", "Out"),
            ("اجاره برنامه‌ای دریافتی", "In"),
            ("اجاره برنامه‌ای واگذاری", "Out"),
            ("اجاره غیر برنامه‌ای دریافتی", "In"),
            ("اجاره غیر برنامه‌ای واگذاری", "Out")
        };

        foreach (var (title, direction) in rows)
        {
            if (!await context.RentalTypes.AnyAsync(x => x.Title == title && x.Direction == direction))
                context.RentalTypes.Add(new RentalType { Title = title, Direction = direction, CreatedAt = DateTime.UtcNow });
        }
    }
}
