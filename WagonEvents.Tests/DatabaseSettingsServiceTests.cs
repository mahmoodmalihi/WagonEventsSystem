using WagonEvents.Core.Models;
using WagonEvents.Data.Services;

namespace WagonEvents.Tests;

/// <summary>
/// تست‌های واحد برای DatabaseSettingsService
/// </summary>
public class DatabaseSettingsServiceTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly string _settingsFilePath;
    private readonly DatabaseSettingsService _service;

    public DatabaseSettingsServiceTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "WagonEventsTests", Guid.NewGuid().ToString("N"));
        _settingsFilePath = Path.Combine(_tempDirectory, "dbsettings.json");
        _service = new DatabaseSettingsService(_settingsFilePath);
    }

    [Fact]
    public void SaveAndLoadSettings_ReturnsSavedSettings()
    {
        var settings = new DatabaseSettings
        {
            ServerName = "localhost",
            Port = "1433",
            DatabaseName = "WagonEvents",
            AuthenticationType = "SqlServer",
            Username = "sa",
            EncryptedPassword = _service.EncryptPassword("StrongPassword123"),
            EncryptConnection = true,
            TrustServerCertificate = true
        };

        _service.Save(settings);
        var loaded = _service.Load();

        Assert.Equal(settings.ServerName, loaded.ServerName);
        Assert.Equal(settings.Port, loaded.Port);
        Assert.Equal(settings.DatabaseName, loaded.DatabaseName);
        Assert.Equal(settings.AuthenticationType, loaded.AuthenticationType);
        Assert.Equal(settings.Username, loaded.Username);
        Assert.Equal("StrongPassword123", _service.DecryptPassword(loaded.EncryptedPassword));
        Assert.True(loaded.EncryptConnection);
        Assert.True(loaded.TrustServerCertificate);
    }

    [Fact]
    public void Save_PasswordIsNotSavedAsPlainText()
    {
        var settings = new DatabaseSettings
        {
            ServerName = "localhost",
            DatabaseName = "WagonEvents",
            AuthenticationType = "SqlServer",
            Username = "sa",
            EncryptedPassword = _service.EncryptPassword("PlainTextPassword")
        };

        _service.Save(settings);
        var json = File.ReadAllText(_settingsFilePath);

        Assert.DoesNotContain("PlainTextPassword", json);
        Assert.Equal("PlainTextPassword", _service.DecryptPassword(_service.Load().EncryptedPassword));
    }

    [Fact]
    public void BuildConnectionString_SqlAuthentication_ReturnsSqlConnectionString()
    {
        var settings = new DatabaseSettings
        {
            ServerName = "localhost",
            Port = "1433",
            DatabaseName = "WagonEvents",
            AuthenticationType = "SqlServer",
            Username = "sa",
            EncryptedPassword = _service.EncryptPassword("Password123"),
            EncryptConnection = true,
            TrustServerCertificate = true
        };

        var connectionString = _service.BuildConnectionString(settings);

        Assert.Contains("Data Source=localhost,1433", connectionString);
        Assert.Contains("Initial Catalog=WagonEvents", connectionString);
        Assert.Contains("User ID=sa", connectionString);
        Assert.Contains("Password=Password123", connectionString);
        Assert.Contains("Encrypt=True", connectionString);
        Assert.Contains("Trust Server Certificate=True", connectionString);
        Assert.DoesNotContain("Integrated Security=True", connectionString);
    }

    [Fact]
    public void BuildConnectionString_WindowsAuthentication_ReturnsIntegratedSecurityConnectionString()
    {
        var settings = new DatabaseSettings
        {
            ServerName = ".\\SQLEXPRESS",
            DatabaseName = "WagonEvents",
            AuthenticationType = "Windows",
            EncryptConnection = false,
            TrustServerCertificate = true
        };

        var connectionString = _service.BuildConnectionString(settings);

        Assert.Contains("Data Source=.\\SQLEXPRESS", connectionString);
        Assert.Contains("Initial Catalog=WagonEvents", connectionString);
        Assert.Contains("Integrated Security=True", connectionString);
        Assert.Contains("Encrypt=False", connectionString);
        Assert.Contains("Trust Server Certificate=True", connectionString);
        Assert.DoesNotContain("User ID=", connectionString);
        Assert.DoesNotContain("Password=", connectionString);
    }

    [Fact]
    public void BuildConnectionString_EmptyPort_DoesNotCreateCommaInServerName()
    {
        var settings = new DatabaseSettings
        {
            ServerName = "localhost",
            Port = "",
            DatabaseName = "WagonEvents",
            AuthenticationType = "Windows"
        };

        var connectionString = _service.BuildConnectionString(settings);

        Assert.Contains("Data Source=localhost", connectionString);
        Assert.DoesNotContain("Data Source=localhost,", connectionString);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDirectory))
            Directory.Delete(_tempDirectory, recursive: true);
    }
}
