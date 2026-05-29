using WagonEvents.Core.Common;
using WagonEvents.Core.DTOs.Reports;

namespace WagonEvents.Data.Services;

/// <summary>
/// رابط سرویس گزارش‌ها
/// </summary>
public interface IReportService
{
    Task<OperationResult<DailyStatusReportDto>> GetDailyStatusReportAsync(DailyStatusReportFilterDto filter);

    Task<OperationResult<IReadOnlyList<WagonHistoryReportItemDto>>> GetWagonHistoryReportAsync(WagonHistoryReportFilterDto filter);

    Task<OperationResult<IReadOnlyList<ContractorReportItemDto>>> GetContractorReportAsync(ContractorReportFilterDto filter);

    Task<OperationResult<IReadOnlyList<RouteMovementReportItemDto>>> GetRouteMovementReportAsync(RouteMovementReportFilterDto filter);
}
