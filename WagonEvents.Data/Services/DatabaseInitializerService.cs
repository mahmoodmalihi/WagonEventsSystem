using Microsoft.EntityFrameworkCore;
using WagonEvents.Data.DbContexts;
using WagonEvents.Data.Seed;

namespace WagonEvents.Data.Services;

/// <summary>
/// سرویس مقداردهی اولیه دیتابیس
/// </summary>
public class DatabaseInitializerService : IDatabaseInitializerService
{
    private readonly AppDbContext _context;

    public DatabaseInitializerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task InitializeAsync()
    {
        // ایجاد دیتابیس در صورت عدم وجود
        await _context.Database.EnsureCreatedAsync();

        // ایجاد جدول‌ها و ستون‌های جدید در دیتابیس‌های موجود
        await DatabaseSchemaUpdater.EnsureSchemaAsync(_context);

        // اجرای مقداردهی اولیه
        await DatabaseSeeder.SeedAsync(_context);
    }
}
