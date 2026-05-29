namespace WagonEvents.Core.DTOs.Reports;

/// <summary>
/// فیلتر بازه تاریخ برای گزارش‌ها
/// </summary>
public class DateRangeReportFilterDto
{
    public string? FromDatePersian { get; set; }

    public string? ToDatePersian { get; set; }
}
