using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;
using WagonEvents.Data.Seed;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

/// <summary>
/// ViewModel صفحه تنظیمات دیتابیس
/// </summary>
public partial class DatabaseSettingsViewModel : ViewModelBase
{
    private readonly IDatabaseSettingsService _settingsService;
    private readonly IDatabaseConnectionService _connectionService;

    [ObservableProperty]
    private string _serverName = string.Empty;

    [ObservableProperty]
    private string _port = string.Empty;

    [ObservableProperty]
    private string _databaseName = string.Empty;

    [ObservableProperty]
    private string _authenticationType = "Windows";

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _encryptConnection = true;

    [ObservableProperty]
    private bool _trustServerCertificate;

    [ObservableProperty]
    private string _connectionTestResult = string.Empty;

    [ObservableProperty]
    private bool _isConnectionTestSuccess;

    [ObservableProperty]
    private bool _canCreateSampleData1404 = true;

    [ObservableProperty]
    private bool _canInitializeDatabase;

    [ObservableProperty]
    private bool _areTablesInitialized;

    [ObservableProperty]
    private string _databaseConnectionStatus = "اتصال بررسی نشده است.";

    [ObservableProperty]
    private string _tablesInitializationStatus = "جداول هنوز ایجاد یا بروزرسانی نشده‌اند.";

    [ObservableProperty]
    private string _sampleData1404Status = "دیتای نمونه ایجاد نشده است.";

    public bool IsSqlServerAuthentication =>
        string.Equals(AuthenticationType, "SqlServer", StringComparison.OrdinalIgnoreCase);

    public DatabaseSettingsViewModel(
        IDatabaseSettingsService settingsService,
        IDatabaseConnectionService connectionService)
    {
        _settingsService = settingsService;
        _connectionService = connectionService;
        LoadSettings();
    }

    private void LoadSettings()
    {
        var settings = _settingsService.Load();
        ServerName = settings.ServerName;
        Port = settings.Port ?? string.Empty;
        DatabaseName = settings.DatabaseName;
        AuthenticationType = settings.AuthenticationType;
        Username = settings.Username ?? string.Empty;
        EncryptConnection = settings.EncryptConnection;
        TrustServerCertificate = settings.TrustServerCertificate;
    }

    partial void OnAuthenticationTypeChanged(string value)
    {
        OnPropertyChanged(nameof(IsSqlServerAuthentication));
    }

    [RelayCommand]
    private async Task TestConnectionAsync()
    {
        IsBusy = true;
        BusyMessage = "در حال بررسی اتصال...";
        ConnectionTestResult = string.Empty;

        try
        {
            if (!ValidateCurrentSettings())
                return;

            var connectionString = BuildCurrentConnectionString();
            var result = await _connectionService.TestConnectionWithMessageAsync(connectionString);
            IsConnectionTestSuccess = result.IsSuccess;
            CanInitializeDatabase = result.IsSuccess;
            DatabaseConnectionStatus = result.IsSuccess ? "اتصال برقرار است." : "اتصال به دیتابیس برقرار نیست.";
            ConnectionTestResult = result.IsSuccess ? "اتصال برقرار است." : result.Message;
            if (result.IsSuccess)
                await RefreshSampleDataStateAsync();
        }
        catch (Exception ex)
        {
            IsConnectionTestSuccess = false;
            CanInitializeDatabase = false;
            DatabaseConnectionStatus = "اتصال به دیتابیس برقرار نیست.";
            ConnectionTestResult = $"اتصال به دیتابیس برقرار نشد. جزئیات خطا: {GetDetailedError(ex)}";
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    [RelayCommand]
    private void SaveSettings()
    {
        var currentSettings = _settingsService.Load();
        var encryptedPassword = string.IsNullOrEmpty(Password) &&
                                string.Equals(AuthenticationType, "SqlServer", StringComparison.OrdinalIgnoreCase)
            ? currentSettings.EncryptedPassword
            : _settingsService.EncryptPassword(Password);

        var settings = new DatabaseSettings
        {
            ServerName = ServerName,
            Port = string.IsNullOrWhiteSpace(Port) ? null : Port.Trim(),
            DatabaseName = DatabaseName,
            AuthenticationType = AuthenticationType,
            Username = Username,
            EncryptedPassword = encryptedPassword,
            EncryptConnection = EncryptConnection,
            TrustServerCertificate = TrustServerCertificate
        };

        _settingsService.Save(settings);
        ConnectionTestResult = "تنظیمات با موفقیت ذخیره شد.";
        IsConnectionTestSuccess = true;
        CanInitializeDatabase = false;
        AreTablesInitialized = false;
        DatabaseConnectionStatus = "اتصال بررسی نشده است.";
        TablesInitializationStatus = "جداول هنوز ایجاد یا بروزرسانی نشده‌اند.";
        SampleData1404Status = "دیتای نمونه ایجاد نشده است.";
    }

    [RelayCommand]
    private async Task InitializeDatabaseAsync()
    {
        IsBusy = true;
        BusyMessage = "در حال ایجاد یا بروزرسانی جداول...";
        ConnectionTestResult = string.Empty;

        try
        {
            if (!ValidateCurrentSettings())
                return;

            var connectionString = BuildCurrentConnectionString();
            var options = _connectionService.GetDbContextOptions(connectionString);

            await using var context = new AppDbContext(options);
            await context.Database.EnsureCreatedAsync();
            await DatabaseSchemaUpdater.EnsureSchemaAsync(context);
            await DatabaseSeeder.SeedAsync(context);

            ConnectionTestResult = "جداول دیتابیس با موفقیت ایجاد یا بروزرسانی شدند.";
            IsConnectionTestSuccess = true;
            CanInitializeDatabase = true;
            AreTablesInitialized = true;
            TablesInitializationStatus = "جداول آماده هستند.";
            await RefreshSampleDataStateAsync();
        }
        catch (Exception ex)
        {
            IsConnectionTestSuccess = false;
            AreTablesInitialized = false;
            TablesInitializationStatus = "جداول هنوز ایجاد یا بروزرسانی نشده‌اند.";
            ConnectionTestResult = $"بروزرسانی دیتابیس با خطا مواجه شد. جزئیات خطا: {GetDetailedError(ex)}";
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    private string BuildCurrentConnectionString()
    {
        var currentSettings = _settingsService.Load();
        var encryptedPassword = string.IsNullOrEmpty(Password) &&
                                string.Equals(AuthenticationType, "SqlServer", StringComparison.OrdinalIgnoreCase)
            ? currentSettings.EncryptedPassword
            : _settingsService.EncryptPassword(Password);

        var settings = new DatabaseSettings
        {
            ServerName = ServerName,
            Port = string.IsNullOrWhiteSpace(Port) ? null : Port.Trim(),
            DatabaseName = DatabaseName,
            AuthenticationType = AuthenticationType,
            Username = Username,
            EncryptedPassword = encryptedPassword,
            EncryptConnection = EncryptConnection,
            TrustServerCertificate = TrustServerCertificate
        };

        return _settingsService.BuildConnectionString(settings);
    }

    [RelayCommand]
    public async Task RefreshSampleDataStateAsync()
    {
        try
        {
            if (!ValidateCurrentSettings())
                return;

            var connectionString = BuildCurrentConnectionString();
            var options = _connectionService.GetDbContextOptions(connectionString);
            await using var context = new AppDbContext(options);
            var service = new SampleDataService(context);
            AreTablesInitialized = await HasRequiredTablesAsync(context);
            TablesInitializationStatus = AreTablesInitialized ? "جداول آماده هستند." : "جداول هنوز ایجاد یا بروزرسانی نشده‌اند.";
            var hasSampleData = AreTablesInitialized && await service.HasSampleData1404Async();
            CanCreateSampleData1404 = AreTablesInitialized && !hasSampleData;
            SampleData1404Status = hasSampleData
                ? "دیتای نمونه سال ۱۴۰۴ قبلاً ایجاد شده است."
                : "دیتای نمونه ایجاد نشده است.";
            if (hasSampleData)
                ConnectionTestResult = "دیتای نمونه سال ۱۴۰۴ قبلاً ایجاد شده است.";
        }
        catch
        {
            AreTablesInitialized = false;
            CanCreateSampleData1404 = false;
            TablesInitializationStatus = "جداول هنوز ایجاد یا بروزرسانی نشده‌اند.";
            SampleData1404Status = "دیتای نمونه ایجاد نشده است.";
        }
    }

    [RelayCommand]
    private async Task CreateSampleData1404Async()
    {
        IsBusy = true;
        BusyMessage = "در حال ایجاد دیتای نمونه سال ۱۴۰۴...";
        ConnectionTestResult = string.Empty;

        try
        {
            if (!ValidateCurrentSettings())
                return;

            var connectionString = BuildCurrentConnectionString();
            var connectionResult = await _connectionService.TestConnectionWithMessageAsync(connectionString);
            if (!connectionResult.IsSuccess)
            {
                IsConnectionTestSuccess = false;
                ConnectionTestResult = "ابتدا اتصال به دیتابیس را بررسی کنید.";
                return;
            }

            var options = _connectionService.GetDbContextOptions(connectionString);
            await using var context = new AppDbContext(options);
            if (!await HasRequiredTablesAsync(context))
            {
                IsConnectionTestSuccess = false;
                ConnectionTestResult = "ابتدا جداول دیتابیس را ایجاد یا بروزرسانی کنید.";
                return;
            }

            var sampleService = new SampleDataService(context);
            if (await sampleService.HasSampleData1404Async())
            {
                CanCreateSampleData1404 = false;
                IsConnectionTestSuccess = false;
                ConnectionTestResult = "دیتای نمونه سال ۱۴۰۴ قبلاً ایجاد شده است.";
                SampleData1404Status = "دیتای نمونه سال ۱۴۰۴ قبلاً ایجاد شده است.";
                return;
            }

            var confirm = MessageBox.Show(
                "آیا از ایجاد دیتای نمونه سال ۱۴۰۴ مطمئن هستید؟",
                "تأیید ایجاد دیتای نمونه",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
                return;

            var result = await sampleService.CreateSampleData1404Async("database-settings");
            if (result.IsSuccess)
            {
                CanCreateSampleData1404 = false;
                IsConnectionTestSuccess = true;
                ConnectionTestResult = "دیتای نمونه سال ۱۴۰۴ با موفقیت ایجاد شد.";
                SampleData1404Status = "دیتای نمونه سال ۱۴۰۴ با موفقیت ایجاد شد.";
            }
            else
            {
                IsConnectionTestSuccess = false;
                ConnectionTestResult = result.ErrorMessage ?? "خطا در ایجاد دیتای نمونه سال ۱۴۰۴.";
            }
        }
        catch (Exception ex)
        {
            IsConnectionTestSuccess = false;
            ConnectionTestResult = $"خطا در ایجاد دیتای نمونه سال ۱۴۰۴. جزئیات خطا: {GetDetailedError(ex)}";
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    private static async Task<bool> HasRequiredTablesAsync(AppDbContext context)
    {
        try
        {
            _ = await context.WagonTypes.Take(1).CountAsync();
            _ = await context.Wagons.Take(1).CountAsync();
            _ = await context.StatusLevel1.Take(1).CountAsync();
            _ = await context.StatusLevel2.Take(1).CountAsync();
            _ = await context.StatusLevel3.Take(1).CountAsync();
            _ = await context.Stations.Take(1).CountAsync();
            _ = await context.Routes.Take(1).CountAsync();
            _ = await context.Contractors.Take(1).CountAsync();
            _ = await context.CompanyRoles.Take(1).CountAsync();
            _ = await context.ExactLocations.Take(1).CountAsync();
            _ = await context.SampleDataRuns.Take(1).CountAsync();
            _ = await context.RailwayMovementRequests.Take(1).CountAsync();
            _ = await context.MovementPrograms.Take(1).CountAsync();
            _ = await context.MovementProgramDates.Take(1).CountAsync();
            _ = await context.MovementProgramLegs.Take(1).CountAsync();
            _ = await context.MovementProgramWagons.Take(1).CountAsync();
            _ = await context.MovementPlans.Take(1).CountAsync();
            _ = await context.MovementPlanExceptions.Take(1).CountAsync();
            _ = await context.FleetAllocations.Take(1).CountAsync();
            _ = await context.RentalTypes.Take(1).CountAsync();
            _ = await context.WagonRentalPlans.Take(1).CountAsync();
            _ = await context.WagonMaintenancePlans.Take(1).CountAsync();
            _ = await context.WagonDetachments.Take(1).CountAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private bool ValidateCurrentSettings()
    {
        if (string.IsNullOrWhiteSpace(ServerName))
        {
            IsConnectionTestSuccess = false;
            ConnectionTestResult = "نام سرور یا IP الزامی است.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(DatabaseName))
        {
            IsConnectionTestSuccess = false;
            ConnectionTestResult = "نام دیتابیس الزامی است.";
            return false;
        }

        if (IsSqlServerAuthentication)
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                IsConnectionTestSuccess = false;
                ConnectionTestResult = "نام کاربری SQL Server الزامی است.";
                return false;
            }

            var currentSettings = _settingsService.Load();
            if (string.IsNullOrEmpty(Password) && string.IsNullOrEmpty(currentSettings.EncryptedPassword))
            {
                IsConnectionTestSuccess = false;
                ConnectionTestResult = "رمز عبور SQL Server الزامی است.";
                return false;
            }
        }

        return true;
    }

    private static string GetDetailedError(Exception ex)
    {
        var baseMessage = ex.GetBaseException().Message;
        return string.IsNullOrWhiteSpace(baseMessage) ? ex.Message : baseMessage;
    }
}
