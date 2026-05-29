using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Common;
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

    public async Task<OperationResult> InitializeAsync()
    {
        try
        {
            if (!_context.Database.IsRelational() ||
                _context.Database.ProviderName?.Contains("SqlServer", StringComparison.OrdinalIgnoreCase) != true)
                return OperationResult.Failure("اتصال به دیتابیس برقرار نیست.");

            // ایجاد دیتابیس در صورت عدم وجود
            await _context.Database.EnsureCreatedAsync();

            // ایجاد جدول‌ها و ستون‌ها و ایندکس‌های جدید در دیتابیس‌های موجود
            await DatabaseSchemaUpdater.EnsureSchemaAsync(_context);

            // اجرای مقداردهی اولیه بدون تکرار
            await DatabaseSeeder.SeedAsync(_context);

            return OperationResult.Success();
        }
        catch
        {
            return OperationResult.Failure("بروزرسانی دیتابیس با خطا مواجه شد.");
        }
    }
}
