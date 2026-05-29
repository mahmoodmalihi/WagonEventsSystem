using WagonEvents.Core.Common;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Helpers;
using WagonEvents.Core.Models;
using WagonEvents.Core.Validation;
using WagonEvents.Data.Repositories;

namespace WagonEvents.Data.Services;

/// <summary>
/// سرویس مدیریت رویداد واگن
/// </summary>
public class WagonEventService : IWagonEventService
{
    private readonly IWagonEventRepository _repository;

    public WagonEventService(IWagonEventRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<IEnumerable<WagonEventDto>>> GetAllAsync()
    {
        try
        {
            var entities = await _repository.GetAllAsync();
            var dtos = entities.Select(MapToDto);
            return OperationResult<IEnumerable<WagonEventDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return OperationResult<IEnumerable<WagonEventDto>>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<IEnumerable<WagonEventDto>>> GetFilteredAsync(WagonEventFilterDto filter)
    {
        try
        {
            var entities = await _repository.GetFilteredAsync(filter);
            var dtos = entities.Select(MapToDto);
            return OperationResult<IEnumerable<WagonEventDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return OperationResult<IEnumerable<WagonEventDto>>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<PagedResultDto<WagonEventDto>>> GetPagedAsync(WagonEventFilterDto filter)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(filter.FromDatePersian) &&
                !PersianDateHelper.TryParsePersianDate(filter.FromDatePersian, out _))
                return OperationResult<PagedResultDto<WagonEventDto>>.Failure("تاریخ شروع معتبر نیست.");

            if (!string.IsNullOrWhiteSpace(filter.ToDatePersian) &&
                !PersianDateHelper.TryParsePersianDate(filter.ToDatePersian, out _))
                return OperationResult<PagedResultDto<WagonEventDto>>.Failure("تاریخ پایان معتبر نیست.");

            var pageNumber = filter.PageNumber <= 0 ? 1 : filter.PageNumber;
            var pageSize = filter.PageSize <= 0 ? 50 : filter.PageSize;
            filter.PageNumber = pageNumber;
            filter.PageSize = pageSize;

            var (items, totalCount) = await _repository.GetPagedAsync(filter);
            var result = new PagedResultDto<WagonEventDto>
            {
                Items = items.Select(MapToDto).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return OperationResult<PagedResultDto<WagonEventDto>>.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult<PagedResultDto<WagonEventDto>>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<WagonEventDto>> GetByIdAsync(int id)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity is null)
                return OperationResult<WagonEventDto>.Failure("رویداد مورد نظر یافت نشد.");
            return OperationResult<WagonEventDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return OperationResult<WagonEventDto>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<WagonEventDto>> CreateAsync(WagonEventDto dto)
    {
        try
        {
            var model = MapToModel(dto);
            var validation = WagonEventValidator.Validate(model);
            if (!validation.IsValid)
                return OperationResult<WagonEventDto>.Failure(validation.ErrorMessage);

            var created = await _repository.AddAsync(model);
            return OperationResult<WagonEventDto>.Success(MapToDto(created));
        }
        catch (Exception ex)
        {
            return OperationResult<WagonEventDto>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<WagonEventDto>> UpdateAsync(WagonEventDto dto)
    {
        try
        {
            var model = MapToModel(dto);
            var validation = WagonEventValidator.Validate(model);
            if (!validation.IsValid)
                return OperationResult<WagonEventDto>.Failure(validation.ErrorMessage);

            var updated = await _repository.UpdateAsync(model);
            return OperationResult<WagonEventDto>.Success(MapToDto(updated));
        }
        catch (Exception ex)
        {
            return OperationResult<WagonEventDto>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        try
        {
            await _repository.DeleteAsync(id);
            return OperationResult.Success();
        }
        catch (Exception ex)
        {
            return OperationResult.Failure(ex.Message);
        }
    }

    private static WagonEventDto MapToDto(WagonEvent model) => new()
    {
        EventId = model.EventId,
        WagonId = model.WagonId,
        WagonTypeId = model.WagonTypeId,
        StatusLevel1Id = model.StatusLevel1Id,
        StatusLevel2Id = model.StatusLevel2Id,
        StatusLevel3Id = model.StatusLevel3Id,
        ExactLocationId = model.ExactLocationId,
        RouteId = model.RouteId,
        FromStationId = model.FromStationId,
        ToStationId = model.ToStationId,
        ContractorId = model.ContractorId,
        CompanyRoleId = model.CompanyRoleId,
        EventDatePersian = PersianDateHelper.ToPersianDate(model.EventDate),
        WagonNumber = model.WagonNumber,
        WagonType = model.WagonType,
        Status = model.Status,
        StatusSub1 = model.StatusSub1,
        StatusSub2 = model.StatusSub2,
        StatusSub3 = model.StatusSub3,
        Location1 = model.Location1,
        Location2 = model.Location2,
        Location3 = model.Location3,
        RouteCode = model.RouteCode,
        FromStation = model.FromStation,
        ToStation = model.ToStation,
        DistanceKm = model.DistanceKm,
        CompanyContractor = model.CompanyContractor,
        CompanyContractorRole = model.CompanyContractorRole,
        CreatedBy = model.CreatedBy,
        Description = model.Description,
        CreatedAtPersian = PersianDateHelper.ToPersianDateTime(model.CreatedAt),
        UpdatedAtPersian = model.UpdatedAt.HasValue ? PersianDateHelper.ToPersianDateTime(model.UpdatedAt.Value) : null
    };

    private static WagonEvent MapToModel(WagonEventDto dto) => new()
    {
        EventId = dto.EventId,
        WagonId = dto.WagonId,
        WagonTypeId = dto.WagonTypeId,
        StatusLevel1Id = dto.StatusLevel1Id,
        StatusLevel2Id = dto.StatusLevel2Id,
        StatusLevel3Id = dto.StatusLevel3Id,
        ExactLocationId = dto.ExactLocationId,
        RouteId = dto.RouteId,
        FromStationId = dto.FromStationId,
        ToStationId = dto.ToStationId,
        ContractorId = dto.ContractorId,
        CompanyRoleId = dto.CompanyRoleId,
        EventDate = PersianDateHelper.FromPersianDate(dto.EventDatePersian),
        WagonNumber = dto.WagonNumber,
        WagonType = dto.WagonType,
        Status = dto.Status,
        StatusSub1 = dto.StatusSub1,
        StatusSub2 = dto.StatusSub2,
        StatusSub3 = dto.StatusSub3,
        Location1 = dto.Location1,
        Location2 = dto.Location2,
        Location3 = dto.Location3,
        RouteCode = dto.RouteCode,
        FromStation = dto.FromStation,
        ToStation = dto.ToStation,
        DistanceKm = dto.DistanceKm,
        CompanyContractor = dto.CompanyContractor,
        CompanyContractorRole = dto.CompanyContractorRole,
        CreatedBy = dto.CreatedBy,
        Description = dto.Description
    };
}
