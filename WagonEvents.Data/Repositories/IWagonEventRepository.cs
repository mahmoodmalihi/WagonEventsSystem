using WagonEvents.Core.Models;
using WagonEvents.Core.DTOs;

namespace WagonEvents.Data.Repositories;

/// <summary>
/// اینترفیس مخزن رویداد واگن
/// </summary>
public interface IWagonEventRepository
{
    Task<IEnumerable<WagonEvent>> GetAllAsync();
    Task<IEnumerable<WagonEvent>> GetFilteredAsync(WagonEventFilterDto filter);
    Task<(IEnumerable<WagonEvent> Items, int TotalCount)> GetPagedAsync(WagonEventFilterDto filter);
    Task<WagonEvent?> GetByIdAsync(int id);
    Task<WagonEvent> AddAsync(WagonEvent entity);
    Task<WagonEvent> UpdateAsync(WagonEvent entity);
    Task DeleteAsync(int id);
}
