namespace WagonEvents.Core.DTOs;

/// <summary>
/// DTO فیلتر جستجوی رویدادهای واگن
/// </summary>
public class WagonEventFilterDto
{
    /// <summary>تاریخ شروع به فرمت شمسی (yyyy/MM/dd)</summary>
    public string? FromDatePersian { get; set; }

    /// <summary>تاریخ پایان به فرمت شمسی (yyyy/MM/dd)</summary>
    public string? ToDatePersian { get; set; }

    public string? WagonNumber { get; set; }

    public string? WagonType { get; set; }

    public string? Status { get; set; }

    public string? StatusSub1 { get; set; }

    public string? StatusSub2 { get; set; }

    public string? StatusSub3 { get; set; }

    public string? CompanyContractor { get; set; }

    public string? CompanyContractorRole { get; set; }

    public int? RouteCode { get; set; }

    public string? FromStation { get; set; }

    public string? ToStation { get; set; }

    public string? Location3 { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 50;
}
