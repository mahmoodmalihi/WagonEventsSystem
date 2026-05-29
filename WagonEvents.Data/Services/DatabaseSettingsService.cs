using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using WagonEvents.Core.Models;

namespace WagonEvents.Data.Services;

/// <summary>
/// سرویس مدیریت تنظیمات دیتابیس و رشته اتصال
/// </summary>
public class DatabaseSettingsService : IDatabaseSettingsService
{
    private static readonly string SettingsFolder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WagonEventsSystem");

    private static readonly string SettingsFilePath =
        Path.Combine(SettingsFolder, "dbsettings.json");

    private readonly string _settingsFilePath;

    public DatabaseSettingsService()
        : this(SettingsFilePath)
    {
    }

    public DatabaseSettingsService(string settingsFilePath)
    {
        _settingsFilePath = settingsFilePath;
    }

    public DatabaseSettings Load()
    {
        if (!File.Exists(_settingsFilePath))
            return new DatabaseSettings();

        try
        {
            var json = File.ReadAllText(_settingsFilePath, Encoding.UTF8);
            return JsonSerializer.Deserialize<DatabaseSettings>(json) ?? new DatabaseSettings();
        }
        catch
        {
            return new DatabaseSettings();
        }
    }

    public void Save(DatabaseSettings settings)
    {
        var settingsFolder = Path.GetDirectoryName(_settingsFilePath);
        if (!string.IsNullOrWhiteSpace(settingsFolder))
            Directory.CreateDirectory(settingsFolder);

        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_settingsFilePath, json, Encoding.UTF8);
    }

    public string EncryptPassword(string plainPassword)
    {
        if (string.IsNullOrEmpty(plainPassword))
            return string.Empty;

        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("رمزنگاری رمز عبور فقط روی ویندوز پشتیبانی می‌شود.");

        var bytes = Encoding.UTF8.GetBytes(plainPassword);
        var encrypted = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(encrypted);
    }

    public string DecryptPassword(string? encryptedPassword)
    {
        if (string.IsNullOrEmpty(encryptedPassword))
            return string.Empty;

        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("رمزگشایی رمز عبور فقط روی ویندوز پشتیبانی می‌شود.");

        try
        {
            var bytes = Convert.FromBase64String(encryptedPassword);
            var decrypted = ProtectedData.Unprotect(bytes, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(decrypted);
        }
        catch
        {
            return string.Empty;
        }
    }

    public string BuildConnectionString(DatabaseSettings settings)
    {
        var server = settings.ServerName.Trim();
        var port = settings.Port?.Trim();
        var dataSource = string.IsNullOrEmpty(port) ? server : $"{server},{port}";

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = dataSource,
            InitialCatalog = settings.DatabaseName.Trim(),
            Encrypt = settings.EncryptConnection,
            TrustServerCertificate = settings.TrustServerCertificate,
            ConnectTimeout = 10
        };

        if (IsSqlServerAuthentication(settings.AuthenticationType))
        {
            builder.UserID = settings.Username?.Trim() ?? string.Empty;
            builder.Password = DecryptPassword(settings.EncryptedPassword);
            builder.IntegratedSecurity = false;
        }
        else
        {
            builder.IntegratedSecurity = true;
        }

        return builder.ConnectionString;
    }

    private static bool IsSqlServerAuthentication(string? authenticationType)
    {
        return string.Equals(authenticationType, "SqlServer", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(authenticationType, "SQL Server", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(authenticationType, "Sql", StringComparison.OrdinalIgnoreCase);
    }
}
