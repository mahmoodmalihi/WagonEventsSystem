namespace WagonEvents.Core.DTOs;

/// <summary>
/// DTO رویداد واگن برای انتقال داده بین لایه‌ها
/// </summary>
public class WagonEventDto
{
    public int EventId { get; set; }

    /// <summary>تاریخ رویداد به فرمت شمسی (yyyy/MM/dd)</summary>
    public string EventDatePersian { get; set; } = string.Empty;

    public string WagonNumber { get; set; } = string.Empty;

    public int? WagonId { get; set; }

    public string? WagonType { get; set; }

    public int? WagonTypeId { get; set; }

    public string Status { get; set; } = string.Empty;

    public bool UsesSelectedMasterData =>
        WagonId.HasValue &&
        (!string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase) || RouteId.HasValue) &&
        StatusLevel1Id.HasValue &&
        StatusLevel2Id.HasValue &&
        StatusLevel3Id.HasValue &&
        CompanyRoleId.HasValue;

    public string StatusSub1 { get; set; } = string.Empty;

    public int? StatusLevel1Id { get; set; }

    public string StatusSub2 { get; set; } = string.Empty;

    public int? StatusLevel2Id { get; set; }

    public string StatusSub3 { get; set; } = string.Empty;

    public int? StatusLevel3Id { get; set; }

    public string? Location1 { get; set; }

    public string? Location2 { get; set; }

    public string? Location3 { get; set; }

    public int? ExactLocationId { get; set; }

    public int? RouteCode { get; set; }

    public int? RouteId { get; set; }

    public string? FromStation { get; set; }

    public int? FromStationId { get; set; }

    public string? ToStation { get; set; }

    public int? ToStationId { get; set; }

    public int DistanceKm { get; set; }

    public string? CompanyContractor { get; set; }

    public int? ContractorId { get; set; }

    public string CompanyContractorRole { get; set; } = string.Empty;

    public int? CompanyRoleId { get; set; }

    public string? CreatedBy { get; set; }

    public string? Description { get; set; }

    public string CreatedAtPersian { get; set; } = string.Empty;

    public string? UpdatedAtPersian { get; set; }
}
