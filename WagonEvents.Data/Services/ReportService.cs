using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Common;
using WagonEvents.Core.DTOs.Reports;
using WagonEvents.Core.Helpers;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

/// <summary>
/// سرویس گزارش‌ها با فیلتر سمت سرور
/// </summary>
public class ReportService : IReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<DailyStatusReportDto>> GetDailyStatusReportAsync(DailyStatusReportFilterDto filter)
    {
        try
        {
            var query = _context.WagonEvents.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.DatePersian))
            {
                if (!PersianDateHelper.TryParsePersianDate(filter.DatePersian, out var date))
                    return OperationResult<DailyStatusReportDto>.Failure("تاریخ معتبر نیست.");

                query = query.Where(e => e.EventDate >= date && e.EventDate < date.AddDays(1));
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
                query = query.Where(e => e.Status == filter.Status);

            if (!string.IsNullOrWhiteSpace(filter.Contractor))
                query = query.Where(e => e.CompanyContractor != null && e.CompanyContractor.Contains(filter.Contractor));

            var report = new DailyStatusReportDto
            {
                ActiveCount = await query.CountAsync(e => e.Status == "Active"),
                StopCount = await query.CountAsync(e => e.Status == "Stop"),
                StatusSub1Counts = await CreateCountListAsync(query, e => e.StatusSub1),
                StatusSub2Counts = await CreateCountListAsync(query, e => e.StatusSub2),
                StatusSub3Counts = await CreateCountListAsync(query, e => e.StatusSub3)
            };

            return OperationResult<DailyStatusReportDto>.Success(report);
        }
        catch (Exception ex)
        {
            return OperationResult<DailyStatusReportDto>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<IReadOnlyList<WagonHistoryReportItemDto>>> GetWagonHistoryReportAsync(WagonHistoryReportFilterDto filter)
    {
        try
        {
            var query = ApplyDateRange(_context.WagonEvents.AsNoTracking(), filter, out var error);
            if (error is not null)
                return OperationResult<IReadOnlyList<WagonHistoryReportItemDto>>.Failure(error);

            if (!string.IsNullOrWhiteSpace(filter.WagonNumber))
                query = query.Where(e => e.WagonNumber.Contains(filter.WagonNumber));

            var entities = await query
                .OrderByDescending(e => e.EventDate)
                .ThenByDescending(e => e.EventId)
                .ToListAsync();

            var items = entities
                .Select(e => new WagonHistoryReportItemDto
                {
                    EventId = e.EventId,
                    EventDatePersian = PersianDateHelper.ToPersianDate(e.EventDate),
                    WagonNumber = e.WagonNumber,
                    WagonType = e.WagonType,
                    Status = e.Status,
                    StatusSub1 = e.StatusSub1,
                    StatusSub2 = e.StatusSub2,
                    StatusSub3 = e.StatusSub3,
                    Location1 = e.Location1,
                    Location2 = e.Location2,
                    Location3 = e.Location3,
                    RouteCode = e.RouteCode,
                    FromStation = e.FromStation,
                    ToStation = e.ToStation,
                    DistanceKm = e.DistanceKm,
                    CompanyContractor = e.CompanyContractor,
                    CompanyContractorRole = e.CompanyContractorRole,
                    Description = e.Description
                })
                .ToList();

            return OperationResult<IReadOnlyList<WagonHistoryReportItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            return OperationResult<IReadOnlyList<WagonHistoryReportItemDto>>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<IReadOnlyList<ContractorReportItemDto>>> GetContractorReportAsync(ContractorReportFilterDto filter)
    {
        try
        {
            var query = ApplyDateRange(_context.WagonEvents.AsNoTracking(), filter, out var error);
            if (error is not null)
                return OperationResult<IReadOnlyList<ContractorReportItemDto>>.Failure(error);

            if (!string.IsNullOrWhiteSpace(filter.Contractor))
                query = query.Where(e => e.CompanyContractor != null && e.CompanyContractor.Contains(filter.Contractor));

            var items = await query
                .GroupBy(e => new
                {
                    Contractor = e.CompanyContractor ?? string.Empty,
                    Role = e.CompanyContractorRole
                })
                .Select(g => new ContractorReportItemDto
                {
                    Contractor = g.Key.Contractor,
                    Role = g.Key.Role,
                    Count = g.Count()
                })
                .OrderByDescending(e => e.Count)
                .ThenBy(e => e.Contractor)
                .ToListAsync();

            return OperationResult<IReadOnlyList<ContractorReportItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            return OperationResult<IReadOnlyList<ContractorReportItemDto>>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<IReadOnlyList<RouteMovementReportItemDto>>> GetRouteMovementReportAsync(RouteMovementReportFilterDto filter)
    {
        try
        {
            var query = ApplyDateRange(_context.WagonEvents.AsNoTracking(), filter, out var error);
            if (error is not null)
                return OperationResult<IReadOnlyList<RouteMovementReportItemDto>>.Failure(error);

            query = query.Where(e =>
                e.Status == "Active" &&
                e.RouteCode.HasValue &&
                e.FromStation != null &&
                e.ToStation != null);

            if (filter.RouteCode.HasValue)
                query = query.Where(e => e.RouteCode == filter.RouteCode.Value);

            if (!string.IsNullOrWhiteSpace(filter.FromStation))
                query = query.Where(e => e.FromStation != null && e.FromStation.Contains(filter.FromStation));

            if (!string.IsNullOrWhiteSpace(filter.ToStation))
                query = query.Where(e => e.ToStation != null && e.ToStation.Contains(filter.ToStation));

            var entities = await query
                .OrderByDescending(e => e.EventDate)
                .ThenByDescending(e => e.EventId)
                .ToListAsync();

            var items = entities
                .Select(e => new RouteMovementReportItemDto
                {
                    EventId = e.EventId,
                    EventDatePersian = PersianDateHelper.ToPersianDate(e.EventDate),
                    WagonNumber = e.WagonNumber,
                    RouteCode = e.RouteCode!.Value,
                    FromStation = e.FromStation!,
                    ToStation = e.ToStation!,
                    DistanceKm = e.DistanceKm,
                    CompanyContractor = e.CompanyContractor
                })
                .ToList();

            return OperationResult<IReadOnlyList<RouteMovementReportItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            return OperationResult<IReadOnlyList<RouteMovementReportItemDto>>.Failure(ex.Message);
        }
    }

    private static IQueryable<WagonEvent> ApplyDateRange(IQueryable<WagonEvent> query, DateRangeReportFilterDto filter, out string? error)
    {
        error = null;

        if (!string.IsNullOrWhiteSpace(filter.FromDatePersian))
        {
            if (!PersianDateHelper.TryParsePersianDate(filter.FromDatePersian, out var fromDate))
            {
                error = "از تاریخ معتبر نیست.";
                return query;
            }

            query = query.Where(e => e.EventDate >= fromDate);
        }

        if (!string.IsNullOrWhiteSpace(filter.ToDatePersian))
        {
            if (!PersianDateHelper.TryParsePersianDate(filter.ToDatePersian, out var toDate))
            {
                error = "تا تاریخ معتبر نیست.";
                return query;
            }

            query = query.Where(e => e.EventDate < toDate.AddDays(1));
        }

        return query;
    }

    private static async Task<IReadOnlyList<ReportCountDto>> CreateCountListAsync(
        IQueryable<WagonEvent> query,
        System.Linq.Expressions.Expression<Func<WagonEvent, string>> selector)
    {
        return await query
            .GroupBy(selector)
            .Select(g => new ReportCountDto
            {
                Title = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(e => e.Count)
            .ThenBy(e => e.Title)
            .ToListAsync();
    }
}
