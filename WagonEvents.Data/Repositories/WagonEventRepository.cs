using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Models;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Helpers;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Repositories;

/// <summary>
/// پیاده‌سازی مخزن رویداد واگن
/// </summary>
public class WagonEventRepository : IWagonEventRepository
{
    private readonly AppDbContext _context;

    public WagonEventRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WagonEvent>> GetAllAsync()
    {
        return await _context.WagonEvents
            .OrderByDescending(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<WagonEvent>> GetFilteredAsync(WagonEventFilterDto filter)
    {
        var query = ApplyFilters(_context.WagonEvents.AsNoTracking(), filter);

        return await query.OrderByDescending(e => e.EventDate).ToListAsync();
    }

    public async Task<(IEnumerable<WagonEvent> Items, int TotalCount)> GetPagedAsync(WagonEventFilterDto filter)
    {
        var pageNumber = filter.PageNumber <= 0 ? 1 : filter.PageNumber;
        var pageSize = filter.PageSize <= 0 ? 50 : filter.PageSize;
        var query = ApplyFilters(_context.WagonEvents.AsNoTracking(), filter);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(e => e.EventDate)
            .ThenByDescending(e => e.EventId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    private static IQueryable<WagonEvent> ApplyFilters(IQueryable<WagonEvent> query, WagonEventFilterDto filter)
    {

        if (!string.IsNullOrWhiteSpace(filter.FromDatePersian))
        {
            if (PersianDateHelper.TryParsePersianDate(filter.FromDatePersian, out var fromDate))
                query = query.Where(e => e.EventDate >= fromDate);
        }

        if (!string.IsNullOrWhiteSpace(filter.ToDatePersian))
        {
            if (PersianDateHelper.TryParsePersianDate(filter.ToDatePersian, out var toDate))
                query = query.Where(e => e.EventDate < toDate.AddDays(1));
        }

        if (!string.IsNullOrWhiteSpace(filter.WagonNumber))
            query = query.Where(e => e.WagonNumber.Contains(filter.WagonNumber));

        if (!string.IsNullOrWhiteSpace(filter.WagonType))
            query = query.Where(e => e.WagonType != null && e.WagonType.Contains(filter.WagonType));

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(e => e.Status == filter.Status);

        if (!string.IsNullOrWhiteSpace(filter.StatusSub1))
            query = query.Where(e => e.StatusSub1 == filter.StatusSub1);

        if (!string.IsNullOrWhiteSpace(filter.StatusSub2))
            query = query.Where(e => e.StatusSub2 == filter.StatusSub2);

        if (!string.IsNullOrWhiteSpace(filter.StatusSub3))
            query = query.Where(e => e.StatusSub3 == filter.StatusSub3);

        if (!string.IsNullOrWhiteSpace(filter.CompanyContractor))
            query = query.Where(e => e.CompanyContractor != null && e.CompanyContractor.Contains(filter.CompanyContractor));

        if (!string.IsNullOrWhiteSpace(filter.CompanyContractorRole))
            query = query.Where(e => e.CompanyContractorRole == filter.CompanyContractorRole);

        if (filter.RouteCode.HasValue)
            query = query.Where(e => e.RouteCode == filter.RouteCode.Value);

        if (!string.IsNullOrWhiteSpace(filter.FromStation))
            query = query.Where(e => e.FromStation != null && e.FromStation.Contains(filter.FromStation));

        if (!string.IsNullOrWhiteSpace(filter.ToStation))
            query = query.Where(e => e.ToStation != null && e.ToStation.Contains(filter.ToStation));

        if (!string.IsNullOrWhiteSpace(filter.Location3))
            query = query.Where(e => e.Location3 != null && e.Location3.Contains(filter.Location3));

        return query;
    }

    public async Task<WagonEvent?> GetByIdAsync(int id)
    {
        return await _context.WagonEvents.FindAsync(id);
    }

    public async Task<WagonEvent> AddAsync(WagonEvent entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        _context.WagonEvents.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<WagonEvent> UpdateAsync(WagonEvent entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _context.WagonEvents.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.WagonEvents.FindAsync(id);
        if (entity is not null)
        {
            _context.WagonEvents.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
