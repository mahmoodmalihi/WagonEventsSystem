using WagonEvents.Core.Common;
using WagonEvents.Core.DTOs;

namespace WagonEvents.Data.Services;

/// <summary>
/// اینترفیس سرویس رویداد واگن
/// </summary>
public interface IWagonEventService
{
    Task<OperationResult<IEnumerable<WagonEventDto>>> GetAllAsync();
    Task<OperationResult<IEnumerable<WagonEventDto>>> GetFilteredAsync(WagonEventFilterDto filter);
    Task<OperationResult<PagedResultDto<WagonEventDto>>> GetPagedAsync(WagonEventFilterDto filter);
    Task<OperationResult<WagonEventDto>> GetByIdAsync(int id);
    Task<OperationResult<WagonEventDto>> CreateAsync(WagonEventDto dto);
    Task<OperationResult<WagonEventDto>> UpdateAsync(WagonEventDto dto);
    Task<OperationResult> DeleteAsync(int id);
}
