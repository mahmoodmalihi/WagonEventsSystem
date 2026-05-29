namespace WagonEvents.Core.DTOs.Reports;

/// <summary>
/// فیلتر گزارش مسیرهای حرکتی
/// </summary>
public class RouteMovementReportFilterDto : DateRangeReportFilterDto
{
    public int? RouteCode { get; set; }

    public string? FromStation { get; set; }

    public string? ToStation { get; set; }
}
