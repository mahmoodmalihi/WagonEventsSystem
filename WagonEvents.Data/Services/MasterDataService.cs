using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.DTOs;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

public class MasterDataService : IMasterDataService
{
    private readonly AppDbContext _context;

    public MasterDataService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LookupItemDto>> GetActiveWagonTypesAsync() =>
        await _context.WagonTypes.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Title)
            .Select(x => new LookupItemDto { Id = x.Id, Title = x.Title, IsActive = x.IsActive })
            .ToListAsync();

    public async Task<IReadOnlyList<WagonLookupDto>> GetActiveWagonsAsync() =>
        await _context.Wagons.AsNoTracking()
            .Include(x => x.WagonType)
            .Where(x => x.IsActive)
            .OrderBy(x => x.WagonNumber)
            .Select(x => new WagonLookupDto
            {
                Id = x.Id,
                WagonNumber = x.WagonNumber,
                WagonTypeId = x.WagonTypeId,
                WagonTypeTitle = x.WagonType != null ? x.WagonType.Title : null,
                IsActive = x.IsActive
            })
            .ToListAsync();

    public async Task<IReadOnlyList<StatusLevel1LookupDto>> GetStatusLevel1Async(string status) =>
        await _context.StatusLevel1.AsNoTracking()
            .Where(x => x.IsActive && x.Status == status)
            .OrderBy(x => x.Title)
            .Select(x => new StatusLevel1LookupDto { Id = x.Id, Status = x.Status, Title = x.Title, IsActive = x.IsActive })
            .ToListAsync();

    public async Task<IReadOnlyList<StatusLevel2LookupDto>> GetStatusLevel2Async(int statusLevel1Id) =>
        await _context.StatusLevel2.AsNoTracking()
            .Where(x => x.IsActive && x.StatusLevel1Id == statusLevel1Id)
            .OrderBy(x => x.Title)
            .Select(x => new StatusLevel2LookupDto { Id = x.Id, StatusLevel1Id = x.StatusLevel1Id, Title = x.Title, IsActive = x.IsActive })
            .ToListAsync();

    public async Task<IReadOnlyList<StatusLevel3LookupDto>> GetStatusLevel3Async(int statusLevel2Id) =>
        await _context.StatusLevel3.AsNoTracking()
            .Where(x => x.IsActive && x.StatusLevel2Id == statusLevel2Id)
            .OrderBy(x => x.Title)
            .Select(x => new StatusLevel3LookupDto { Id = x.Id, StatusLevel2Id = x.StatusLevel2Id, Title = x.Title, IsActive = x.IsActive })
            .ToListAsync();

    public async Task<IReadOnlyList<StationLookupDto>> GetActiveStationsAsync() =>
        await _context.Stations.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Title)
            .Select(x => new StationLookupDto { Id = x.Id, Title = x.Title, Code = x.Code, IsActive = x.IsActive })
            .ToListAsync();

    public async Task<IReadOnlyList<RouteLookupDto>> GetActiveRoutesAsync() =>
        await _context.Routes.AsNoTracking()
            .Include(x => x.FromStation)
            .Include(x => x.ToStation)
            .Where(x => x.IsActive)
            .OrderBy(x => x.RouteCode)
            .Select(x => new RouteLookupDto
            {
                Id = x.Id,
                Title = x.RouteCode.ToString(),
                RouteCode = x.RouteCode,
                FromStationId = x.FromStationId,
                FromStationTitle = x.FromStation!.Title,
                ToStationId = x.ToStationId,
                ToStationTitle = x.ToStation!.Title,
                DistanceKm = x.DistanceKm,
                IsActive = x.IsActive
            })
            .ToListAsync();

    public async Task<IReadOnlyList<LookupItemDto>> GetActiveContractorsAsync() =>
        await ActiveTitleQuery(_context.Contractors);

    public async Task<IReadOnlyList<LookupItemDto>> GetActiveCompanyRolesAsync() =>
        await ActiveTitleQuery(_context.CompanyRoles);

    public async Task<IReadOnlyList<LookupItemDto>> GetActiveExactLocationsAsync() =>
        await ActiveTitleQuery(_context.ExactLocations);

    private static Task<List<LookupItemDto>> ActiveTitleQuery<T>(DbSet<T> set)
        where T : Core.Models.MasterDataEntity =>
        set.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Title)
            .Select(x => new LookupItemDto { Id = x.Id, Title = x.Title, IsActive = x.IsActive })
            .ToListAsync();
}
