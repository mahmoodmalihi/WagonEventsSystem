using WagonEvents.Core.Models;

namespace WagonEvents.Data.Services;

/// <summary>
/// اینترفیس سرویس تنظیمات دیتابیس
/// </summary>
public interface IDatabaseSettingsService
{
    /// <summary>بارگذاری تنظیمات از فایل</summary>
    DatabaseSettings Load();

    /// <summary>ذخیره تنظیمات در فایل</summary>
    void Save(DatabaseSettings settings);

    /// <summary>رمزنگاری رمز عبور با DPAPI</summary>
    string EncryptPassword(string plainPassword);

    /// <summary>رمزگشایی رمز عبور با DPAPI</summary>
    string DecryptPassword(string? encryptedPassword);

    /// <summary>ساخت رشته اتصال از تنظیمات</summary>
    string BuildConnectionString(DatabaseSettings settings);
}