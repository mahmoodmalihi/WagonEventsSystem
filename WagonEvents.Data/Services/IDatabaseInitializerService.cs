namespace WagonEvents.Data.Services;

using WagonEvents.Core.Common;

/// <summary>
/// اینترفیس سرویس مقداردهی اولیه دیتابیس
/// </summary>
public interface IDatabaseInitializerService
{
    /// <summary>ایجاد دیتابیس و اجرای مقداردهی اولیه</summary>
    Task<OperationResult> InitializeAsync();
}
