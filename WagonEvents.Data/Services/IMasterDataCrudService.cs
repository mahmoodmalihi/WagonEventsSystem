using WagonEvents.Core.Common;
using WagonEvents.Core.DTOs;

namespace WagonEvents.Data.Services;

public interface IMasterDataCrudService
{
    Task<IReadOnlyList<LookupItemDto>> SearchAsync(string sectionKey, string? searchText);
    Task<OperationResult> CreateAsync(string sectionKey, string title);
    Task<OperationResult> UpdateAsync(string sectionKey, int id, string title);
    Task<OperationResult> ActivateAsync(string sectionKey, int id);
    Task<OperationResult> DeactivateAsync(string sectionKey, int id);
}
