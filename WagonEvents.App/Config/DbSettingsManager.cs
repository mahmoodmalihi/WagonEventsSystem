using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace WagonEvents.App.Config;

/// <summary>
/// مدیریت ذخیره و بارگذاری تنظیمات دیتابیس از AppData
/// </summary>
public static class DbSettingsManager
{
    private static readonly string SettingsFolder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WagonEventsSystem");

    private static readonly string SettingsFilePath =
        Path.Combine(SettingsFolder, "dbsettings.json");

    /// <summary>بارگذاری تنظیمات از فایل</summary>
    public static DbSettings Load()
    {
        if (!File.Exists(SettingsFilePath))
            return new DbSettings();

        var json = File.ReadAllText(SettingsFilePath, Encoding.UTF8);
        return JsonConvert.DeserializeObject<DbSettings>(json) ?? new DbSettings();
    }

    /// <summary>ذخیره تنظیمات در فایل</summary>
    public static void Save(DbSettings settings)
    {
        Directory.CreateDirectory(SettingsFolder);
        var json = JsonConvert.SerializeObject(settings, Formatting.Indented);
        File.WriteAllText(SettingsFilePath, json, Encoding.UTF8);
    }

    /// <summary>رمزنگاری رمز عبور با DPAPI</summary>
    public static string EncryptPassword(string plainPassword)
    {
        if (string.IsNullOrEmpty(plainPassword)) return string.Empty;
        var bytes = Encoding.UTF8.GetBytes(plainPassword);
        var encrypted = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(encrypted);
    }

    /// <summary>رمزگشایی رمز عبور با DPAPI</summary>
    public static string DecryptPassword(string encryptedPassword)
    {
        if (string.IsNullOrEmpty(encryptedPassword)) return string.Empty;
        var bytes = Convert.FromBase64String(encryptedPassword);
        var decrypted = ProtectedData.Unprotect(bytes, null, DataProtectionScope.CurrentUser);
        return Encoding.UTF8.GetString(decrypted);
    }

    /// <summary>ساخت رشته اتصال از تنظیمات</summary>
    public static string BuildConnectionString(DbSettings settings)
    {
        if (settings.UseWindowsAuthentication)
        {
            return $"Server={settings.Server},{settings.Port};Database={settings.DatabaseName};Integrated Security=True;TrustServerCertificate=True;";
        }

        var password = DecryptPassword(settings.EncryptedPassword);
        return $"Server={settings.Server},{settings.Port};Database={settings.DatabaseName};User Id={settings.Username};Password={password};TrustServerCertificate=True;";
    }
}
