using System.Globalization;
using System.Text.RegularExpressions;

namespace WagonEvents.Core.Helpers;

/// <summary>
/// کمک‌کننده تبدیل تاریخ شمسی و میلادی
/// </summary>
public static class PersianDateHelper
{
    private static readonly PersianCalendar _persianCalendar = new();

    // اعداد فارسی: ۰۱۲۳۴۵۶۷۸۹
    // اعداد عربی: ٠١٢٣٤٥٦٧٨٩
    private static readonly Dictionary<char, char> PersianToEnglishMap = new()
    {
        { '۰', '0' }, { '۱', '1' }, { '۲', '2' }, { '۳', '3' }, { '۴', '4' },
        { '۵', '5' }, { '۶', '6' }, { '۷', '7' }, { '۸', '8' }, { '۹', '9' },
        { '٠', '0' }, { '١', '1' }, { '٢', '2' }, { '٣', '3' }, { '٤', '4' },
        { '٥', '5' }, { '٦', '6' }, { '٧', '7' }, { '٨', '8' }, { '٩', '9' }
    };

    /// <summary>
    /// تبدیل اعداد فارسی و عربی به اعداد انگلیسی
    /// </summary>
    public static string NormalizePersianDigits(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var chars = input.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (PersianToEnglishMap.TryGetValue(chars[i], out char englishDigit))
                chars[i] = englishDigit;
        }
        return new string(chars);
    }

    /// <summary>
    /// تبدیل تاریخ میلادی به رشته شمسی با فرمت yyyy/MM/dd
    /// </summary>
    public static string ToPersianDate(DateTime date)
    {
        int year = _persianCalendar.GetYear(date);
        int month = _persianCalendar.GetMonth(date);
        int day = _persianCalendar.GetDayOfMonth(date);
        return $"{year:D4}/{month:D2}/{day:D2}";
    }

    /// <summary>
    /// تبدیل تاریخ و زمان میلادی به رشته شمسی با فرمت yyyy/MM/dd HH:mm:ss
    /// </summary>
    public static string ToPersianDateTime(DateTime dateTime)
    {
        int year = _persianCalendar.GetYear(dateTime);
        int month = _persianCalendar.GetMonth(dateTime);
        int day = _persianCalendar.GetDayOfMonth(dateTime);
        return $"{year:D4}/{month:D2}/{day:D2} {dateTime.Hour:D2}:{dateTime.Minute:D2}:{dateTime.Second:D2}";
    }

    /// <summary>
    /// نام ماه شمسی
    /// </summary>
    public static string GetPersianMonthName(int month) => month switch
    {
        1 => "فروردین",
        2 => "اردیبهشت",
        3 => "خرداد",
        4 => "تیر",
        5 => "مرداد",
        6 => "شهریور",
        7 => "مهر",
        8 => "آبان",
        9 => "آذر",
        10 => "دی",
        11 => "بهمن",
        12 => "اسفند",
        _ => throw new ArgumentOutOfRangeException(nameof(month), "ماه باید بین 1 تا 12 باشد.")
    };

    /// <summary>
    /// تعداد روزهای ماه شمسی
    /// </summary>
    public static int GetDaysInPersianMonth(int year, int month)
    {
        if (month < 1 || month > 12)
            throw new ArgumentOutOfRangeException(nameof(month), "ماه باید بین 1 تا 12 باشد.");

        return _persianCalendar.GetDaysInMonth(year, month);
    }

    public static int GetPersianYear(DateTime date) => _persianCalendar.GetYear(date);

    public static int GetPersianMonth(DateTime date) => _persianCalendar.GetMonth(date);

    public static int GetPersianDay(DateTime date) => _persianCalendar.GetDayOfMonth(date);

    /// <summary>
    /// تبدیل رشته شمسی (yyyy/MM/dd) به DateTime میلادی
    /// throw می‌کند در صورت نامعتبر بودن
    /// </summary>
    public static DateTime FromPersianDate(string persianDate)
    {
        if (string.IsNullOrWhiteSpace(persianDate))
            throw new ArgumentException("تاریخ شمسی نمی‌تواند خالی باشد.", nameof(persianDate));

        // نرمال‌سازی اعداد فارسی/عربی
        persianDate = NormalizePersianDigits(persianDate.Trim());

        var parts = persianDate.Split('/');
        if (parts.Length != 3)
            throw new FormatException($"فرمت تاریخ شمسی نامعتبر است: {persianDate}. فرمت مورد انتظار: yyyy/MM/dd");

        if (!int.TryParse(parts[0], out int year) ||
            !int.TryParse(parts[1], out int month) ||
            !int.TryParse(parts[2], out int day))
            throw new FormatException($"فرمت تاریخ شمسی نامعتبر است: {persianDate}");

        // اعتبارسنجی محدوده
        if (year < 1 || year > 9999)
            throw new ArgumentOutOfRangeException(nameof(persianDate), "سال باید بین 1 تا 9999 باشد.");

        if (month < 1 || month > 12)
            throw new ArgumentOutOfRangeException(nameof(persianDate), "ماه باید بین 1 تا 12 باشد.");

        if (day < 1 || day > 31)
            throw new ArgumentOutOfRangeException(nameof(persianDate), "روز باید بین 1 تا 31 باشد.");

        try
        {
            return _persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
        }
        catch
        {
            throw new FormatException($"تاریخ شمسی نامعتبر است: {persianDate}");
        }
    }

    /// <summary>
    /// تلاش برای تبدیل رشته شمسی به DateTime میلادی
    /// </summary>
    public static bool TryParsePersianDate(string persianDate, out DateTime date)
    {
        date = default;
        try
        {
            date = FromPersianDate(persianDate);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// بررسی معتبر بودن رشته تاریخ شمسی
    /// </summary>
    public static bool IsValidPersianDate(string persianDate)
    {
        return TryParsePersianDate(persianDate, out _);
    }

    // --- متدهای نگهداری برای سازگاری با کد موجود ---
    /// <summary>
    /// (منسوخ) تبدیل تاریخ میلادی به رشته شمسی - معادل ToPersianDate
    /// </summary>
    [Obsolete("Use ToPersianDate instead")]
    public static string ToPersinaString(DateTime dateTime) => ToPersianDate(dateTime);

    /// <summary>
    /// (منسوخ) تبدیل تاریخ شمسی به DateOnly - معادل استفاده از FromPersianDate
    /// </summary>
    [Obsolete("Use FromPersianDate instead")]
    public static DateOnly ToGregorianDateOnly(string persianDate)
    {
        var dt = FromPersianDate(persianDate);
        return DateOnly.FromDateTime(dt);
    }

    /// <summary>
    /// (منسوخ) تبدیل تاریخ شمسی به DateTime - معادل FromPersianDate
    /// </summary>
    [Obsolete("Use FromPersianDate instead")]
    public static DateTime ToGregorianDateTime(string persianDate) => FromPersianDate(persianDate);

    /// <summary>
    /// (منسوخ) دریافت تاریخ امروز به فرمت شمسی
    /// </summary>
    [Obsolete("Use ToPersianDate instead")]
    public static string TodayPersian() => ToPersianDate(DateTime.Today);
}
