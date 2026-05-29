namespace WagonEvents.App.Config;

/// <summary>
/// تنظیمات اتصال به دیتابیس (ذخیره در AppData)
/// </summary>
public class DbSettings
{
    public string Server { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;

    /// <summary>رمز عبور رمزنگاری‌شده با DPAPI</summary>
    public string EncryptedPassword { get; set; } = string.Empty;

    public bool UseWindowsAuthentication { get; set; } = false;
    public int Port { get; set; } = 1433;
}
