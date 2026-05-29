using WagonEvents.Core.Helpers;

namespace WagonEvents.Tests;

/// <summary>
/// تست‌های واحد برای PersianDateHelper
/// </summary>
public class PersianDateHelperTests
{
    [Fact]
    public void ToPersianDate_ValidGregorianDate_ReturnsCorrectPersianString()
    {
        // یک تاریخ مشخص میلادی: 2026-05-28 معادل 1405-03-07
        var gregorianDate = new DateTime(2026, 5, 28);
        var result = PersianDateHelper.ToPersianDate(gregorianDate);
        Assert.Equal("1405/03/07", result);
    }

    [Fact]
    public void FromPersianDate_ValidPersianDate_ReturnsCorrectGregorianDate()
    {
        // 1404/09/28 معادل 2025/12/19
        var result = PersianDateHelper.FromPersianDate("1404/09/28");
        Assert.Equal(new DateTime(2025, 12, 19), result);
    }

    [Fact]
    public void FromPersianDate_InvalidPersianDate_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PersianDateHelper.FromPersianDate("1404/13/01"));
    }

    [Fact]
    public void FromPersianDate_EmptyString_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => PersianDateHelper.FromPersianDate(""));
    }

    [Fact]
    public void FromPersianDate_InvalidFormat_ThrowsFormatException()
    {
        Assert.Throws<FormatException>(() => PersianDateHelper.FromPersianDate("1404-09-28"));
    }

    [Fact]
    public void NormalizePersianDigits_PersianDigits_ConvertsToEnglish()
    {
        var input = "۱۴۰۴/۰۹/۲۸";
        var result = PersianDateHelper.NormalizePersianDigits(input);
        Assert.Equal("1404/09/28", result);
    }

    [Fact]
    public void NormalizePersianDigits_ArabicDigits_ConvertsToEnglish()
    {
        var input = "١٤٠٤/٠٩/٢٨";
        var result = PersianDateHelper.NormalizePersianDigits(input);
        Assert.Equal("1404/09/28", result);
    }

    [Fact]
    public void NormalizePersianDigits_MixedDigits_ConvertsToEnglish()
    {
        var input = "۱۴۰۴/09/۲۸";
        var result = PersianDateHelper.NormalizePersianDigits(input);
        Assert.Equal("1404/09/28", result);
    }

    [Fact]
    public void NormalizePersianDigits_NullInput_ReturnsNull()
    {
        string? input = null;
        var result = PersianDateHelper.NormalizePersianDigits(input!);
        Assert.Null(result);
    }

    [Fact]
    public void NormalizePersianDigits_EmptyInput_ReturnsEmpty()
    {
        var input = "";
        var result = PersianDateHelper.NormalizePersianDigits(input);
        Assert.Equal("", result);
    }

    [Fact]
    public void TryParsePersianDate_ValidDate_ReturnsTrue()
    {
        bool success = PersianDateHelper.TryParsePersianDate("1404/09/28", out var date);
        Assert.True(success);
        Assert.Equal(new DateTime(2025, 12, 19), date);
    }

    [Fact]
    public void TryParsePersianDate_InvalidDate_ReturnsFalse()
    {
        bool success = PersianDateHelper.TryParsePersianDate("1404/13/01", out _);
        Assert.False(success);
    }

    [Fact]
    public void IsValidPersianDate_ValidDate_ReturnsTrue()
    {
        Assert.True(PersianDateHelper.IsValidPersianDate("1404/09/28"));
    }

    [Fact]
    public void IsValidPersianDate_InvalidDate_ReturnsFalse()
    {
        Assert.False(PersianDateHelper.IsValidPersianDate("1404/13/01"));
    }

    [Fact]
    public void ToPersianDateTime_ValidDateTime_ReturnsCorrectFormat()
    {
        // 2026-05-28 14:30:00 => 1405/03/07 14:30:00
        var dateTime = new DateTime(2026, 5, 28, 14, 30, 0);
        var result = PersianDateHelper.ToPersianDateTime(dateTime);
        Assert.Equal("1405/03/07 14:30:00", result);
    }

    [Fact]
    public void FromPersianDate_WithPersianDigits_ReturnsCorrectGregorianDate()
    {
        var result = PersianDateHelper.FromPersianDate("۱۴۰۴/۰۹/۲۸");
        Assert.Equal(new DateTime(2025, 12, 19), result);
    }

    [Fact]
    public void FromPersianDate_WithArabicDigits_ReturnsCorrectGregorianDate()
    {
        var result = PersianDateHelper.FromPersianDate("١٤٠٤/٠٩/٢٨");
        Assert.Equal(new DateTime(2025, 12, 19), result);
    }

    [Fact]
    public void FromPersianDate_InvalidDay_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PersianDateHelper.FromPersianDate("1404/09/32"));
    }

    [Fact]
    public void FromPersianDate_InvalidMonth_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PersianDateHelper.FromPersianDate("1404/00/01"));
    }

    [Fact]
    public void GetPersianMonthName_ValidMonth_ReturnsPersianName()
    {
        Assert.Equal("آذر", PersianDateHelper.GetPersianMonthName(9));
    }

    [Theory]
    [InlineData(1404, 1, 31)]
    [InlineData(1404, 6, 31)]
    [InlineData(1404, 7, 30)]
    [InlineData(1404, 11, 30)]
    [InlineData(1404, 12, 29)]
    public void GetDaysInPersianMonth_ReturnsCorrectDays(int year, int month, int expectedDays)
    {
        Assert.Equal(expectedDays, PersianDateHelper.GetDaysInPersianMonth(year, month));
    }

    [Fact]
    public void GetDaysInPersianMonth_LeapYearEsfand_ReturnsThirtyDays()
    {
        Assert.Equal(30, PersianDateHelper.GetDaysInPersianMonth(1403, 12));
    }

    [Fact]
    public void GetPersianParts_ValidGregorianDate_ReturnsExpectedParts()
    {
        var date = new DateTime(2025, 12, 19);

        Assert.Equal(1404, PersianDateHelper.GetPersianYear(date));
        Assert.Equal(9, PersianDateHelper.GetPersianMonth(date));
        Assert.Equal(28, PersianDateHelper.GetPersianDay(date));
    }

    [Fact]
    public void DateRange_EndBeforeStart_IsInvalid()
    {
        var start = PersianDateHelper.FromPersianDate("1404/09/28");
        var end = PersianDateHelper.FromPersianDate("1404/09/27");

        Assert.True(end < start);
    }

    [Fact]
    public void TodayPersian_CanRoundTripToGregorianDate()
    {
        var todayPersian = PersianDateHelper.ToPersianDate(DateTime.Today);
        var parsed = PersianDateHelper.FromPersianDate(todayPersian);

        Assert.Equal(DateTime.Today, parsed);
    }
}
