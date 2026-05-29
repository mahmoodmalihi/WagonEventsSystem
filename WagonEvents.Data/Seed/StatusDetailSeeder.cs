using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Seed;

/// <summary>
/// مقداردهی اولیه جدول StatusDetails
/// </summary>
public static class StatusDetailSeeder
{
    /// <summary>
    /// مقداردهی اولیه StatusDetails در صورت خالی بودن
    /// </summary>
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.StatusDetails.Any())
            return;

        var statusDetails = new List<StatusDetail>
        {
            new()
            {
                Status = "Active",
                Status2 = "فعال",
                MainId = 1,
                MainDesc = "در حال حرکت",
                StatusDetailId = 1,
                DetailName = "در حال حرکت"
            },
            new()
            {
                Status = "Active",
                Status2 = "فعال",
                MainId = 1,
                MainDesc = "بارگیری",
                StatusDetailId = 2,
                DetailName = "بارگیری"
            },
            new()
            {
                Status = "Active",
                Status2 = "فعال",
                MainId = 1,
                MainDesc = "تخلیه",
                StatusDetailId = 3,
                DetailName = "تخلیه"
            },
            new()
            {
                Status = "Stop",
                Status2 = "متوقف",
                MainId = 2,
                MainDesc = "تعمیرات",
                StatusDetailId = 1,
                DetailName = "تعمیرات اساسی"
            },
            new()
            {
                Status = "Stop",
                Status2 = "متوقف",
                MainId = 2,
                MainDesc = "تعمیرات",
                StatusDetailId = 2,
                DetailName = "تعمیرات جاری"
            },
            new()
            {
                Status = "Stop",
                Status2 = "متوقف",
                MainId = 2,
                MainDesc = "انبار",
                StatusDetailId = 3,
                DetailName = "انبار شده"
            }
        };

        context.StatusDetails.AddRange(statusDetails);
        await context.SaveChangesAsync();
    }
}