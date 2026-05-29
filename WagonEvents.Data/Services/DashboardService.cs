using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.DTOs;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public Task<DashboardSummaryDto> GetTodayDashboardSummaryAsync()
    {
        return GetDashboardSummaryAsync(DateTime.Today);
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(DateTime dashboardDate)
    {
        var date = dashboardDate.Date;
        var totalFleetWagons = await _context.Wagons
            .AsNoTracking()
            .CountAsync(x => x.IsActive);

        var todayEvents = await _context.WagonEvents
            .AsNoTracking()
            .Where(x => x.EventDate.Date == date)
            .Select(x => new DashboardEventRow(
                x.WagonId,
                x.WagonNumber,
                x.Status,
                x.StatusSub1,
                x.StatusSub2,
                x.StatusSub3,
                x.RouteCode,
                x.DistanceKm))
            .ToListAsync();

        var wagonsWithEvents = CountDistinctWagons(todayEvents);
        var rentalRows = todayEvents.Where(IsRental).ToList();
        var activeRows = todayEvents
            .Where(x => x.Status == "Active" && !IsRental(x))
            .ToList();
        var stoppedRows = todayEvents.Where(x => x.Status == "Stop").ToList();

        return new DashboardSummaryDto
        {
            TotalFleetWagons = totalFleetWagons,
            WagonsWithTodayEvents = wagonsWithEvents,
            ActiveToday = CountDistinctWagons(activeRows),
            RentalToday = CountDistinctWagons(rentalRows),
            StoppedToday = CountDistinctWagons(stoppedRows),
            TechnicalStopToday = CountDistinctWagons(stoppedRows.Where(x => x.StatusSub1 == "فنی")),
            NonTechnicalStopToday = CountDistinctWagons(stoppedRows.Where(x => x.StatusSub1 == "غیر فنی")),
            WagonsWithoutTodayEvents = Math.Max(0, totalFleetWagons - wagonsWithEvents),
            ActiveRoutesToday = todayEvents.Count(x => x.Status == "Active" && x.RouteCode.HasValue),
            TotalDistanceKmToday = todayEvents
                .Where(x => x.Status == "Active")
                .Sum(x => x.DistanceKm)
        };
    }

    private static bool IsRental(DashboardEventRow row)
    {
        return row.Status == "Active" &&
               (row.StatusSub1 == "اجاره" || row.StatusSub2 == "اجاره" || row.StatusSub3 == "اجاره");
    }

    private static int CountDistinctWagons(IEnumerable<DashboardEventRow> rows)
    {
        return rows
            .Select(x => x.WagonId.HasValue ? $"id:{x.WagonId.Value}" : $"number:{x.WagonNumber?.Trim()}")
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
    }

    private sealed record DashboardEventRow(
        int? WagonId,
        string WagonNumber,
        string Status,
        string StatusSub1,
        string StatusSub2,
        string StatusSub3,
        int? RouteCode,
        int DistanceKm);
}
