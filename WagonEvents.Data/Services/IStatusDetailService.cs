using WagonEvents.Core.Common;
using WagonEvents.Core.DTOs;

namespace WagonEvents.Data.Services;

/// <summary>
/// رابط سرویس جزئیات وضعیت
/// </summary>
public interface IStatusDetailService
{
    Task<OperationResult<IEnumerable<StatusDetailDto>>> GetAllAsync();
    Task<OperationResult<IEnumerable<StatusDetailDto>>> GetByStatusAsync(string status);
    Task<OperationResult<IEnumerable<StatusDetailDto>>> GetByStatusAndMainIdAsync(string status, int mainId);
}
