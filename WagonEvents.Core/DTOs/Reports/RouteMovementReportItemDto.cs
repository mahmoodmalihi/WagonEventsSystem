namespace WagonEvents.Core.DTOs.Reports;

/// <summary>
/// ردیف گزارش مسیرهای حرکتی
/// </summary>
public class RouteMovementReportItemDto
{
    public int EventId { get; set; }

    public string EventDatePersian { get; set; } = string.Empty;

    public string WagonNumber { get; set; } = string.Empty;

    public int RouteCode { get; set; }

    public string FromStation { get; set; } = string.Empty;

    public string ToStation { get; set; } = string.Empty;

    public int DistanceKm { get; set; }

    public string? CompanyContractor { get; set; }
}
