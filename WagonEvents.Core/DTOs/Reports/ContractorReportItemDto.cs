namespace WagonEvents.Core.DTOs.Reports;

/// <summary>
/// ردیف گزارش عملکرد پیمانکاران
/// </summary>
public class ContractorReportItemDto
{
    public string Contractor { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public int Count { get; set; }
}
