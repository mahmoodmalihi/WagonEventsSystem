namespace WagonEvents.Core.DTOs.Reports;

/// <summary>
/// فیلتر گزارش سوابق رویدادهای واگن
/// </summary>
public class WagonHistoryReportFilterDto : DateRangeReportFilterDto
{
    public string? WagonNumber { get; set; }
}
