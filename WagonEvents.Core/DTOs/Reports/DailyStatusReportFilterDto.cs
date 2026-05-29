namespace WagonEvents.Core.DTOs.Reports;

/// <summary>
/// فیلتر گزارش روزانه وضعیت واگن‌ها
/// </summary>
public class DailyStatusReportFilterDto
{
    public string? DatePersian { get; set; }

    public string? Status { get; set; }

    public string? Contractor { get; set; }
}
