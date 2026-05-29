namespace WagonEvents.Core.DTOs.Reports;

/// <summary>
/// ردیف گزارش سوابق رویدادهای واگن
/// </summary>
public class WagonHistoryReportItemDto
{
    public int EventId { get; set; }

    public string EventDatePersian { get; set; } = string.Empty;

    public string WagonNumber { get; set; } = string.Empty;

    public string? WagonType { get; set; }

    public string Status { get; set; } = string.Empty;

    public string StatusSub1 { get; set; } = string.Empty;

    public string StatusSub2 { get; set; } = string.Empty;

    public string StatusSub3 { get; set; } = string.Empty;

    public string? Location1 { get; set; }

    public string? Location2 { get; set; }

    public string? Location3 { get; set; }

    public int? RouteCode { get; set; }

    public string? FromStation { get; set; }

    public string? ToStation { get; set; }

    public int DistanceKm { get; set; }

    public string? CompanyContractor { get; set; }

    public string CompanyContractorRole { get; set; } = string.Empty;

    public string? Description { get; set; }
}
