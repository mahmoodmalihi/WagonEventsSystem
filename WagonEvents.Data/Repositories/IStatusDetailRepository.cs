using WagonEvents.Core.Models;

namespace WagonEvents.Data.Repositories;

/// <summary>
/// رابط انبار جزئیات وضعیت
/// </summary>
public interface IStatusDetailRepository
{
    Task<IEnumerable<StatusDetail>> GetAllAsync();
    Task<IEnumerable<StatusDetail>> GetByStatusAsync(string status);
    Task<IEnumerable<StatusDetail>> GetByStatusAndMainIdAsync(string status, int mainId);
}
