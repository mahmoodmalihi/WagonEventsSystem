using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

/// <summary>
/// سرویس مدیریت اتصال به دیتابیس
/// </summary>
public class DatabaseConnectionService : IDatabaseConnectionService
{
    private readonly AppDbContext _context;

    public DatabaseConnectionService(AppDbContext context)
    {
        _context = context;
    }

    public string GetConnectionString()
    {
        return _context.Database.GetConnectionString() ?? string.Empty;
    }

    public bool TestConnection()
    {
        try
        {
            return _context.Database.CanConnect();
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            return await _context.Database.CanConnectAsync();
        }
        catch
        {
            return false;
        }
    }

    public bool TestConnection(string connectionString)
    {
        var options = GetDbContextOptions(connectionString);
        using var context = new AppDbContext(options);
        try
        {
            return context.Database.CanConnect();
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> TestConnectionAsync(string connectionString)
    {
        var options = GetDbContextOptions(connectionString);
        await using var context = new AppDbContext(options);
        try
        {
            return await context.Database.CanConnectAsync();
        }
        catch
        {
            return false;
        }
    }

    public async Task<(bool IsSuccess, string Message)> TestConnectionWithMessageAsync(string connectionString)
    {
        var options = GetDbContextOptions(connectionString);
        await using var context = new AppDbContext(options);
        try
        {
            var canConnect = await context.Database.CanConnectAsync();
            return canConnect
                ? (true, "اتصال به دیتابیس با موفقیت برقرار شد.")
                : (false, "اتصال به دیتابیس برقرار نشد.");
        }
        catch (SqlException ex)
        {
            return (false, CreateSqlErrorMessage(ex));
        }
        catch (Exception ex)
        {
            return (false, $"اتصال به دیتابیس برقرار نشد. جزئیات خطا: {ex.Message}");
        }
    }

    public DbContextOptions<AppDbContext> GetDbContextOptions()
    {
        var connectionString = GetConnectionString();
        return GetDbContextOptions(connectionString);
    }

    public DbContextOptions<AppDbContext> GetDbContextOptions(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(connectionString);
        return optionsBuilder.Options;
    }

    public async Task EnsureDatabaseCreatedAsync()
    {
        await _context.Database.MigrateAsync();
    }

    private static string CreateSqlErrorMessage(SqlException ex)
    {
        var hint = ex.Number switch
        {
            2 or 53 or -1 => "نام سرور، نام Instance، پورت یا دسترسی شبکه SQL Server را بررسی کنید.",
            18456 => "نام کاربری یا رمز عبور SQL Server صحیح نیست، یا SQL Server Authentication روی سرور فعال نیست.",
            4060 => "دیتابیس انتخاب‌شده وجود ندارد یا کاربر به آن دسترسی ندارد. در صورت اولین اجرا، گزینه ایجاد / بروزرسانی جداول را اجرا کنید.",
            _ => "تنظیمات SQL Server را بررسی کنید."
        };

        return $"اتصال به دیتابیس برقرار نشد. {hint} جزئیات خطا: {ex.Message}";
    }
}
