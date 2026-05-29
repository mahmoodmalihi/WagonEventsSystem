namespace WagonEvents.Data.Services;

/// <summary>
/// اینترفیس سرویس مقداردهی اولیه دیتابیس
/// </summary>
public interface IDatabaseInitializerService
{
    /// <summary>ایجاد دیتابیس و اجرای مقداردهی اولیه</summary>
    Task InitializeAsync();
}