using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Helpers;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

/// <summary>
/// ViewModel داشبورد وضعیت ناوگان
/// </summary>
public partial class DashboardViewModel : ViewModelBase
{
    private readonly IDashboardService _dashboardService;
    private readonly IDatabaseSettingsService _databaseSettingsService;

    [ObservableProperty]
    private string title = "داشبورد وضعیت ناوگان";

    [ObservableProperty]
    private string todayPersianDate = string.Empty;

    [ObservableProperty]
    private string todayPersianDayName = string.Empty;

    [ObservableProperty]
    private string lastRefreshTime = string.Empty;

    [ObservableProperty]
    private DateTime? dashboardDateGregorian = DateTime.Today;

    [ObservableProperty]
    private string dashboardDatePersian = string.Empty;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public ObservableCollection<DashboardCardViewModel> Cards { get; } = new();

    public DashboardViewModel(IDashboardService dashboardService, IDatabaseSettingsService databaseSettingsService)
    {
        _dashboardService = dashboardService;
        _databaseSettingsService = databaseSettingsService;
        SetTodayHeader();
        DashboardDateGregorian = DateTime.Today;
        DashboardDatePersian = PersianDateHelper.ToPersianDate(DateTime.Today);
        InitializeCards();
    }

    partial void OnDashboardDateGregorianChanged(DateTime? value)
    {
        DashboardDatePersian = value.HasValue ? PersianDateHelper.ToPersianDate(value.Value) : string.Empty;
    }

    [RelayCommand]
    public async Task RefreshDashboardAsync()
    {
        StatusMessage = string.Empty;
        SetTodayHeader();

        if (!DashboardDateGregorian.HasValue)
        {
            StatusMessage = "تاریخ داشبورد معتبر نیست.";
            return;
        }

        var settings = _databaseSettingsService.Load();
        if (string.IsNullOrWhiteSpace(settings.ServerName) || string.IsNullOrWhiteSpace(settings.DatabaseName))
        {
            StatusMessage = "ابتدا تنظیمات اتصال به دیتابیس را تکمیل کنید.";
            ResetCards();
            return;
        }

        IsBusy = true;
        BusyMessage = "در حال بروزرسانی داشبورد...";
        try
        {
            var summary = await _dashboardService.GetDashboardSummaryAsync(DashboardDateGregorian.Value);
            ApplySummary(summary);
            LastRefreshTime = ToPersianDigits(DateTime.Now.ToString("HH:mm"));

            if (summary.TotalFleetWagons == 0)
                StatusMessage = "اطلاعات ناوگان هنوز در اطلاعات پایه ثبت نشده است.";
            else if (summary.WagonsWithTodayEvents == 0)
                StatusMessage = "برای تاریخ امروز رویدادی ثبت نشده است.";
        }
        catch (Exception ex)
        {
            ResetCards();
            StatusMessage = GetFriendlyErrorMessage(ex);
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    private void SetTodayHeader()
    {
        var now = DateTime.Now;
        TodayPersianDate = ToPersianDigits(PersianDateHelper.ToPersianDate(now));
        TodayPersianDayName = GetPersianDayName(now.DayOfWeek);
        if (string.IsNullOrWhiteSpace(LastRefreshTime))
            LastRefreshTime = ToPersianDigits(now.ToString("HH:mm"));
    }

    private void InitializeCards()
    {
        Cards.Clear();
        Cards.Add(new("کل واگن‌های ناوگان", "0", "واگن‌های فعال تعریف‌شده در اطلاعات پایه", "#2563EB"));
        Cards.Add(new("دارای رویداد امروز", "0", "واگن‌هایی که در تاریخ انتخابی رویداد دارند", "#0F766E"));
        Cards.Add(new("فعال امروز", "0", "واگن‌های فعال بدون احتساب اجاره", "#16A34A"));
        Cards.Add(new("اجاره امروز", "0", "واگن‌های دارای وضعیت اجاره", "#7C3AED"));
        Cards.Add(new("متوقف امروز", "0", "واگن‌های متوقف در تاریخ انتخابی", "#DC2626"));
        Cards.Add(new("توقف فنی", "0", "توقف‌های دسته فنی", "#EA580C"));
        Cards.Add(new("توقف غیر فنی", "0", "توقف‌های دسته غیر فنی", "#CA8A04"));
        Cards.Add(new("بدون رویداد امروز", "0", "واگن‌های فعال بدون رویداد در تاریخ انتخابی", "#475569"));
        Cards.Add(new("مسیرهای فعال امروز", "0", "رویدادهای فعال دارای کد مسیر", "#0891B2"));
        Cards.Add(new("کیلومتر ثبت‌شده امروز", "0", "مجموع کیلومتر رویدادهای فعال و اجاره", "#9333EA"));
        Cards.Add(new("برنامه‌های اعلامی امروز", "0", "برنامه‌های ثبت‌شده در ماژول برنامه‌ریزی", "#1D4ED8"));
        Cards.Add(new("برنامه‌های در انتظار تخصیص", "0", "برنامه‌هایی که هنوز تخصیص قطعی ندارند", "#B45309"));
        Cards.Add(new("واگن‌های تخصیص‌یافته امروز", "0", "تخصیص‌های تأیید شده تاریخ انتخابی", "#047857"));
        Cards.Add(new("واگن‌های رزرو امروز", "0", "واگن‌های رزرو شده تاریخ انتخابی", "#6D28D9"));
        Cards.Add(new("واگن‌های منفصل‌شده امروز", "0", "انفصال‌های ثبت‌شده تاریخ انتخابی", "#BE123C"));
        Cards.Add(new("اجاره دریافتی فعال", "0", "واگن‌های اجاره دریافتی در جریان", "#0E7490"));
        Cards.Add(new("اجاره واگذاری فعال", "0", "واگن‌های واگذار شده به اجاره", "#A21CAF"));
        Cards.Add(new("واگن‌های در تعمیرات امروز", "0", "برنامه‌های تعمیرات و خواب فعال", "#C2410C"));
        Cards.Add(new("واگن‌های آماده تخصیص", "0", "واگن‌های بدون مانع تخصیص", "#15803D"));
        Cards.Add(new("مغایرت‌های ثبت‌شده امروز", "0", "مغایرت‌های برنامه و رویداد واقعی", "#B91C1C"));
        Cards.Add(new("آماده اعلام به راه‌آهن", "0", "برنامه‌های آماده اعلام", "#0369A1"));
        Cards.Add(new("تبدیل‌شده به رویداد امروز", "0", "برنامه‌های تبدیل‌شده به WagonEvents", "#4D7C0F"));
    }

    private void ApplySummary(DashboardSummaryDto summary)
    {
        SetCard(0, summary.TotalFleetWagons);
        SetCard(1, summary.WagonsWithTodayEvents);
        SetCard(2, summary.ActiveToday);
        SetCard(3, summary.RentalToday);
        SetCard(4, summary.StoppedToday);
        SetCard(5, summary.TechnicalStopToday);
        SetCard(6, summary.NonTechnicalStopToday);
        SetCard(7, summary.WagonsWithoutTodayEvents);
        SetCard(8, summary.ActiveRoutesToday);
        SetCard(9, summary.TotalDistanceKmToday);
    }

    private void ResetCards()
    {
        foreach (var card in Cards)
            card.Value = "0";
    }

    private void SetCard(int index, int value)
    {
        Cards[index].Value = ToPersianDigits(value.ToString());
    }

    private static string GetPersianDayName(DayOfWeek dayOfWeek) => dayOfWeek switch
    {
        DayOfWeek.Saturday => "شنبه",
        DayOfWeek.Sunday => "یکشنبه",
        DayOfWeek.Monday => "دوشنبه",
        DayOfWeek.Tuesday => "سه‌شنبه",
        DayOfWeek.Wednesday => "چهارشنبه",
        DayOfWeek.Thursday => "پنجشنبه",
        DayOfWeek.Friday => "جمعه",
        _ => string.Empty
    };

    private static string ToPersianDigits(string value)
    {
        return value
            .Replace('0', '۰')
            .Replace('1', '۱')
            .Replace('2', '۲')
            .Replace('3', '۳')
            .Replace('4', '۴')
            .Replace('5', '۵')
            .Replace('6', '۶')
            .Replace('7', '۷')
            .Replace('8', '۸')
            .Replace('9', '۹');
    }

    private static string GetFriendlyErrorMessage(Exception ex)
    {
        var message = ex.GetBaseException().Message;
        if (message.Contains("Invalid object name", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("no such table", StringComparison.OrdinalIgnoreCase))
            return "جدول‌های اطلاعات پایه یا رویدادها در دیتابیس وجود ندارند. ابتدا از صفحه تنظیمات دیتابیس گزینه ایجاد / بروزرسانی جداول را اجرا کنید.";

        if (message.Contains("login failed", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("network-related", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("server was not found", StringComparison.OrdinalIgnoreCase))
            return "اتصال به دیتابیس برقرار نیست. لطفاً تنظیمات دیتابیس را بررسی کنید.";

        return $"خطا در بروزرسانی داشبورد: {message}";
    }
}

public partial class DashboardCardViewModel : ObservableObject
{
    public DashboardCardViewModel(string title, string value, string description, string accentColor)
    {
        Title = title;
        Value = value;
        Description = description;
        AccentColor = accentColor;
    }

    public string Title { get; }

    [ObservableProperty]
    private string value;

    public string Description { get; }

    public string AccentColor { get; }
}
