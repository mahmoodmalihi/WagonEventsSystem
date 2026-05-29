using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WagonEvents.Core.Models;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

/// <summary>
/// ViewModel صفحه تنظیمات اتصال به دیتابیس
/// </summary>
public partial class SettingsViewModel : ViewModelBase
{
    private readonly IDatabaseConnectionService _connectionService;
    private readonly IDatabaseSettingsService _settingsService;

    [ObservableProperty]
    private string _server = string.Empty;

    [ObservableProperty]
    private string _databaseName = string.Empty;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _useWindowsAuthentication;

    [ObservableProperty]
    private int _port = 1433;

    [ObservableProperty]
    private string _connectionTestResult = string.Empty;

    [ObservableProperty]
    private bool _isConnectionTestSuccess;

    public SettingsViewModel(IDatabaseConnectionService connectionService, IDatabaseSettingsService settingsService)
    {
        _connectionService = connectionService;
        _settingsService = settingsService;
        LoadSettings();
    }

    private void LoadSettings()
    {
        var settings = _settingsService.Load();
        Server = settings.ServerName;
        DatabaseName = settings.DatabaseName;
        Username = settings.Username ?? string.Empty;
        UseWindowsAuthentication = string.Equals(settings.AuthenticationType, "Windows", StringComparison.OrdinalIgnoreCase);
        Port = string.IsNullOrWhiteSpace(settings.Port) ? 1433 : int.TryParse(settings.Port, out var parsedPort) ? parsedPort : 1433;
        // رمز عبور را نمایش نمی‌دهیم
    }

    [RelayCommand]
    private void SaveSettings()
    {
        var currentSettings = _settingsService.Load();
        var settings = new DatabaseSettings
        {
            ServerName = Server,
            DatabaseName = DatabaseName,
            AuthenticationType = UseWindowsAuthentication ? "Windows" : "SqlServer",
            Username = Username,
            EncryptedPassword = string.IsNullOrEmpty(Password)
                ? currentSettings.EncryptedPassword
                : _settingsService.EncryptPassword(Password),
            EncryptConnection = currentSettings.EncryptConnection,
            TrustServerCertificate = currentSettings.TrustServerCertificate,
            Port = Port > 0 ? Port.ToString() : null
        };

        _settingsService.Save(settings);
        ConnectionTestResult = "تنظیمات با موفقیت ذخیره شد.";
        IsConnectionTestSuccess = true;
    }

    [RelayCommand]
    private async Task TestConnectionAsync()
    {
        IsBusy = true;
        BusyMessage = "در حال بررسی اتصال...";
        ConnectionTestResult = string.Empty;
        try
        {
            var success = await _connectionService.TestConnectionAsync();
            IsConnectionTestSuccess = success;
            ConnectionTestResult = success
                ? "اتصال به دیتابیس با موفقیت برقرار شد."
                : "اتصال به دیتابیس برقرار نشد. تنظیمات را بررسی کنید.";
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }
}
