using WagonEvents.Core.Common;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Models;
using WagonEvents.Data.Repositories;

namespace WagonEvents.Data.Services;

/// <summary>
/// سرویس جزئیات وضعیت
/// </summary>
public class StatusDetailService : IStatusDetailService
{
    private readonly IStatusDetailRepository _repository;

    public StatusDetailService(IStatusDetailRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<IEnumerable<StatusDetailDto>>> GetAllAsync()
    {
        try
        {
            var items = await _repository.GetAllAsync();
            var dtos = items.Select(MapToDto);
            return OperationResult<IEnumerable<StatusDetailDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return OperationResult<IEnumerable<StatusDetailDto>>.Failure($"خطا در دریافت جزئیات وضعیت: {ex.Message}");
        }
    }

    public async Task<OperationResult<IEnumerable<StatusDetailDto>>> GetByStatusAsync(string status)
    {
        try
        {
            var items = await _repository.GetByStatusAsync(status);
            var dtos = items.Select(MapToDto);
            return OperationResult<IEnumerable<StatusDetailDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return OperationResult<IEnumerable<StatusDetailDto>>.Failure($"خطا در دریافت جزئیات وضعیت: {ex.Message}");
        }
    }

    public async Task<OperationResult<IEnumerable<StatusDetailDto>>> GetByStatusAndMainIdAsync(string status, int mainId)
    {
        try
        {
            var items = await _repository.GetByStatusAndMainIdAsync(status, mainId);
            var dtos = items.Select(MapToDto);
            return OperationResult<IEnumerable<StatusDetailDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return OperationResult<IEnumerable<StatusDetailDto>>.Failure($"خطا در دریافت جزئیات وضعیت: {ex.Message}");
        }
    }

    private static StatusDetailDto MapToDto(StatusDetail model)
    {
        return new StatusDetailDto
        {
            Id = model.Id,
            Status = model.Status,
            Status2 = model.Status2,
            MainId = model.MainId,
            MainDesc = model.MainDesc,
            StatusDetailId = model.StatusDetailId,
            DetailName = model.DetailName
        };
    }
}
