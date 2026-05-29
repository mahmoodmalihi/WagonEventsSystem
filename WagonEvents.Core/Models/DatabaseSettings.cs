namespace WagonEvents.Core.Models;

/// <summary>
/// تنظیمات اتصال به دیتابیس (ذخیره در AppData)
/// </summary>
public class DatabaseSettings
{
    /// <summary>نام سرور</summary>
    public string ServerName { get; set; } = string.Empty;

    /// <summary>پورت (اختیاری)</summary>
    public string? Port { get; set; }

    /// <summary>نام دیتابیس</summary>
    public string DatabaseName { get; set; } = string.Empty;

    /// <summary>نوع احراز هویت: Windows یا SqlServer</summary>
    public string AuthenticationType { get; set; } = "Windows";

    /// <summary>نام کاربری (فقط SqlServer)</summary>
    public string? Username { get; set; }

    /// <summary>رمز عبور رمزنگاری‌شده با DPAPI (فقط SqlServer)</summary>
    public string? EncryptedPassword { get; set; }

    /// <summary>رمزنگاری اتصال</summary>
    public bool EncryptConnection { get; set; } = true;

    /// <summary>اعتماد به گواهی سرور</summary>
    public bool TrustServerCertificate { get; set; } = false;
}