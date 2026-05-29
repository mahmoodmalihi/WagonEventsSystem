using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WagonEvents.App.Services;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

/// <summary>
/// ViewModel اصلی برنامه
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;
    private readonly IDatabaseSettingsService _databaseSettingsService;
    private readonly IDatabaseConnectionService _databaseConnectionService;

    [ObservableProperty]
    private object? _currentViewModel;

    [ObservableProperty]
    private string _title = "سیستم مدیریت رویدادهای واگن";

    [ObservableProperty]
    private string _startupMessage = string.Empty;

    public MainViewModel(
        INavigationService navigationService,
        IDatabaseSettingsService databaseSettingsService,
        IDatabaseConnectionService databaseConnectionService)
    {
        _navigationService = navigationService;
        _databaseSettingsService = databaseSettingsService;
        _databaseConnectionService = databaseConnectionService;
        _navigationService.CurrentViewModelChanged += viewModel => CurrentViewModel = viewModel;
    }

    [RelayCommand]
    private void OpenDashboard()
    {
        StartupMessage = string.Empty;
        _navigationService.NavigateToDashboard();
    }

    [RelayCommand]
    private void OpenEventList()
    {
        StartupMessage = string.Empty;
        _navigationService.NavigateToEventList();
    }

    [RelayCommand]
    private void OpenEventForm()
    {
        StartupMessage = string.Empty;
        _navigationService.NavigateToEventForm();
    }

    [RelayCommand]
    private void OpenReports()
    {
        StartupMessage = string.Empty;
        _navigationService.NavigateToReports();
    }

    [RelayCommand]
    private void OpenMasterData()
    {
        StartupMessage = string.Empty;
        _navigationService.NavigateToMasterData();
    }

    [RelayCommand]
    private void OpenDatabaseSettings()
    {
        StartupMessage = string.Empty;
        _navigationService.NavigateToDatabaseSettings();
    }

    [RelayCommand] private void OpenRailwayMovementRequests() { StartupMessage = string.Empty; _navigationService.NavigateToRailwayMovementRequests(); }
    [RelayCommand] private void OpenMovementPlanCreate() { StartupMessage = string.Empty; _navigationService.NavigateToMovementPlanCreate(); }
    [RelayCommand] private void OpenFleetAllocation() { StartupMessage = string.Empty; _navigationService.NavigateToFleetAllocation(); }
    [RelayCommand] private void OpenReserveWagons() { StartupMessage = string.Empty; _navigationService.NavigateToReserveWagons(); }
    [RelayCommand] private void OpenRentalPlans() { StartupMessage = string.Empty; _navigationService.NavigateToRentalPlans(); }
    [RelayCommand] private void OpenMaintenancePlans() { StartupMessage = string.Empty; _navigationService.NavigateToMaintenancePlans(); }
    [RelayCommand] private void OpenDetachmentReplacement() { StartupMessage = string.Empty; _navigationService.NavigateToDetachmentReplacement(); }
    [RelayCommand] private void OpenPlanningCartable() { StartupMessage = string.Empty; _navigationService.NavigateToPlanningCartable(); }
    [RelayCommand] private void OpenPlanningReports() { StartupMessage = string.Empty; _navigationService.NavigateToPlanningReports(); }

    public async Task InitializeStartupAsync()
    {
        var settings = _databaseSettingsService.Load();
        if (string.IsNullOrWhiteSpace(settings.ServerName) ||
            string.IsNullOrWhiteSpace(settings.DatabaseName))
        {
            StartupMessage = "برای شروع کار، ابتدا تنظیمات اتصال به دیتابیس را وارد کنید.";
            _navigationService.NavigateToDatabaseSettings();
            return;
        }

        IsBusy = true;
        BusyMessage = "در حال بررسی اتصال به دیتابیس...";
        try
        {
            var canConnect = await _databaseConnectionService.TestConnectionAsync();
            if (!canConnect)
            {
                StartupMessage = "اتصال به دیتابیس برقرار نشد. لطفاً تنظیمات دیتابیس را بررسی کنید.";
                _navigationService.NavigateToDatabaseSettings();
                return;
            }

            StartupMessage = string.Empty;
            _navigationService.NavigateToDashboard();
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }
}
