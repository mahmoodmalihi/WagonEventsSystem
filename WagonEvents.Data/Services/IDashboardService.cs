using WagonEvents.Core.DTOs;

namespace WagonEvents.Data.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetTodayDashboardSummaryAsync();

    Task<DashboardSummaryDto> GetDashboardSummaryAsync(DateTime dashboardDate);
}
