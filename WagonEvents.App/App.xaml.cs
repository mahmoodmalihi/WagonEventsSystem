using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WagonEvents.App.Services;
using WagonEvents.App.ViewModels;
using WagonEvents.Data.DbContexts;
using WagonEvents.Data.Repositories;
using WagonEvents.Data.Services;

namespace WagonEvents.App;

/// <summary>
/// منطق راه‌اندازی برنامه
/// </summary>
public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        ConfigureServices(services);
        ServiceProvider = services.BuildServiceProvider();

        var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // تنظیمات دیتابیس
        services.AddSingleton<IDatabaseSettingsService, DatabaseSettingsService>();

        var tempProvider = services.BuildServiceProvider();
        var databaseSettingsService = tempProvider.GetRequiredService<IDatabaseSettingsService>();
        var dbSettings = databaseSettingsService.Load();
        var connectionString = databaseSettingsService.BuildConnectionString(dbSettings);

        // WPF has no per-request scope. Transient data services prevent pages that are
        // resolved from the root provider from sharing one DbContext instance.
        services.AddDbContext<AppDbContext>(
            options => options.UseSqlServer(connectionString),
            contextLifetime: ServiceLifetime.Transient,
            optionsLifetime: ServiceLifetime.Singleton);

        // مخازن
        services.AddTransient<IWagonEventRepository, WagonEventRepository>();
        services.AddTransient<IStatusDetailRepository, StatusDetailRepository>();

        // سرویس‌های داده
        services.AddTransient<IWagonEventService, WagonEventService>();
        services.AddTransient<IStatusDetailService, StatusDetailService>();
        services.AddTransient<IReportService, ReportService>();
        services.AddTransient<IDashboardService, DashboardService>();
        services.AddTransient<IMasterDataService, MasterDataService>();
        services.AddTransient<IMasterDataCrudService, MasterDataCrudService>();
        services.AddTransient<IRouteService, RouteService>();
        services.AddTransient<ISampleDataService, SampleDataService>();
        services.AddTransient<IDatabaseConnectionService, DatabaseConnectionService>();
        services.AddTransient<IDatabaseInitializerService, DatabaseInitializerService>();
        services.AddTransient<IMovementDateGenerationService, MovementDateGenerationService>();
        services.AddTransient<IWagonAvailabilityService, WagonAvailabilityService>();
        services.AddTransient<IPlanningService, PlanningService>();
        services.AddTransient<IPlanningOperationsService, PlanningOperationsService>();

        // سرویس‌های App
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IExcelExportService, ExcelExportService>();

        // ViewModel‌ها
        services.AddTransient<MainViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<EventListViewModel>();
        services.AddTransient<WagonEventListViewModel>();
        services.AddTransient<WagonEventEditViewModel>();
        services.AddTransient<EventFormViewModel>();
        services.AddTransient<ReportsViewModel>();
        services.AddTransient<MasterDataViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<DatabaseSettingsViewModel>();
        services.AddTransient<RailwayMovementRequestViewModel>();
        services.AddTransient<MovementPlanCreateViewModel>();
        services.AddTransient<FleetAllocationViewModel>();
        services.AddTransient<ReserveWagonsViewModel>();
        services.AddTransient<RentalPlanViewModel>();
        services.AddTransient<MaintenancePlanViewModel>();
        services.AddTransient<DetachmentReplacementViewModel>();
        services.AddTransient<PlanningCartableViewModel>();
        services.AddTransient<PlanningReportsViewModel>();

        // پنجره اصلی
        services.AddTransient<MainWindow>();
    }
}
