using Microsoft.EntityFrameworkCore;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

/// <summary>
/// اینترفیس سرویس اتصال به دیتابیس
/// </summary>
public interface IDatabaseConnectionService
{
    /// <summary>دریافت رشته اتصال</summary>
    string GetConnectionString();

    /// <summary>بررسی اتصال به دیتابیس (همگام)</summary>
    bool TestConnection();

    /// <summary>بررسی اتصال به دیتابیس (غیرهمگام)</summary>
    Task<bool> TestConnectionAsync();

    /// <summary>بررسی اتصال به دیتابیس با رشته اتصال مشخص</summary>
    bool TestConnection(string connectionString);

    /// <summary>بررسی اتصال به دیتابیس با رشته اتصال مشخص (غیرهمگام)</summary>
    Task<bool> TestConnectionAsync(string connectionString);

    /// <summary>بررسی اتصال به دیتابیس با پیام خطای قابل نمایش</summary>
    Task<(bool IsSuccess, string Message)> TestConnectionWithMessageAsync(string connectionString);

    /// <summary>دریافت گزینه‌های DbContext بر اساس تنظیمات جاری</summary>
    DbContextOptions<AppDbContext> GetDbContextOptions();

    /// <summary>دریافت گزینه‌های DbContext بر اساس رشته اتصال مشخص</summary>
    DbContextOptions<AppDbContext> GetDbContextOptions(string connectionString);

    /// <summary>اطمینان از ایجاد دیتابیس و اعمال مایگریشن‌ها</summary>
    Task EnsureDatabaseCreatedAsync();
}
