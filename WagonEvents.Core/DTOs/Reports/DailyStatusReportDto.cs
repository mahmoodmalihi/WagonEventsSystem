namespace WagonEvents.Core.DTOs.Reports;

/// <summary>
/// گزارش روزانه وضعیت واگن‌ها
/// </summary>
public class DailyStatusReportDto
{
    public int ActiveCount { get; set; }

    public int StopCount { get; set; }

    public IReadOnlyList<ReportCountDto> StatusSub1Counts { get; set; } = [];

    public IReadOnlyList<ReportCountDto> StatusSub2Counts { get; set; } = [];

    public IReadOnlyList<ReportCountDto> StatusSub3Counts { get; set; } = [];
}
