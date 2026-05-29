namespace WagonEvents.Core.DTOs.Reports;

/// <summary>
/// فیلتر گزارش عملکرد پیمانکاران
/// </summary>
public class ContractorReportFilterDto : DateRangeReportFilterDto
{
    public string? Contractor { get; set; }
}
