using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Common;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

public class MasterDataCrudService : IMasterDataCrudService
{
    private readonly AppDbContext _context;

    public MasterDataCrudService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LookupItemDto>> SearchAsync(string sectionKey, string? searchText)
    {
        var query = GetQuery(sectionKey).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchText))
            query = query.Where(x => x.Title.Contains(searchText));

        return await query
            .OrderByDescending(x => x.IsActive)
            .ThenBy(x => x.Title)
            .Select(x => new LookupItemDto { Id = x.Id, Title = x.Title, IsActive = x.IsActive })
            .ToListAsync();
    }

    public async Task<OperationResult> CreateAsync(string sectionKey, string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return OperationResult.Failure("عنوان الزامی است.");

        if (await GetQuery(sectionKey).AnyAsync(x => x.Title == title.Trim()))
            return OperationResult.Failure("این مقدار قبلاً ثبت شده است.");

        var entity = CreateEntity(sectionKey, title.Trim());
        AddEntity(entity);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(string sectionKey, int id, string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return OperationResult.Failure("عنوان الزامی است.");

        if (await GetQuery(sectionKey).AnyAsync(x => x.Id != id && x.Title == title.Trim()))
            return OperationResult.Failure("این مقدار قبلاً ثبت شده است.");

        var entity = await FindAsync(sectionKey, id);
        if (entity is null)
            return OperationResult.Failure("رکورد مورد نظر یافت نشد.");

        entity.Title = title.Trim();
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> ActivateAsync(string sectionKey, int id) =>
        await SetActiveAsync(sectionKey, id, true);

    public async Task<OperationResult> DeactivateAsync(string sectionKey, int id) =>
        await SetActiveAsync(sectionKey, id, false);

    private async Task<OperationResult> SetActiveAsync(string sectionKey, int id, bool isActive)
    {
        var entity = await FindAsync(sectionKey, id);
        if (entity is null)
            return OperationResult.Failure("رکورد مورد نظر یافت نشد.");

        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    private IQueryable<MasterDataEntity> GetQuery(string sectionKey) => sectionKey switch
    {
        "WagonTypes" => _context.WagonTypes,
        "Contractors" => _context.Contractors,
        "CompanyRoles" => _context.CompanyRoles,
        "ExactLocations" => _context.ExactLocations,
        "Stations" => _context.Stations,
        _ => throw new InvalidOperationException("بخش اطلاعات پایه پشتیبانی نمی‌شود.")
    };

    private async Task<MasterDataEntity?> FindAsync(string sectionKey, int id) => sectionKey switch
    {
        "WagonTypes" => await _context.WagonTypes.FindAsync(id),
        "Contractors" => await _context.Contractors.FindAsync(id),
        "CompanyRoles" => await _context.CompanyRoles.FindAsync(id),
        "ExactLocations" => await _context.ExactLocations.FindAsync(id),
        "Stations" => await _context.Stations.FindAsync(id),
        _ => throw new InvalidOperationException("بخش اطلاعات پایه پشتیبانی نمی‌شود.")
    };

    private void AddEntity(MasterDataEntity entity)
    {
        switch (entity)
        {
            case WagonType wagonType:
                _context.WagonTypes.Add(wagonType);
                break;
            case Contractor contractor:
                _context.Contractors.Add(contractor);
                break;
            case CompanyRole companyRole:
                _context.CompanyRoles.Add(companyRole);
                break;
            case ExactLocation exactLocation:
                _context.ExactLocations.Add(exactLocation);
                break;
            case Station station:
                _context.Stations.Add(station);
                break;
        }
    }

    private static MasterDataEntity CreateEntity(string sectionKey, string title) => sectionKey switch
    {
        "WagonTypes" => new WagonType { Title = title },
        "Contractors" => new Contractor { Title = title },
        "CompanyRoles" => new CompanyRole { Title = title },
        "ExactLocations" => new ExactLocation { Title = title },
        "Stations" => new Station { Title = title },
        _ => throw new InvalidOperationException("بخش اطلاعات پایه پشتیبانی نمی‌شود.")
    };
}
