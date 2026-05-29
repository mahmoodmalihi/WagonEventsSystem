using WagonEvents.Core.DTOs;

namespace WagonEvents.Data.Services;

public interface IMasterDataService
{
    Task<IReadOnlyList<LookupItemDto>> GetActiveWagonTypesAsync();
    Task<IReadOnlyList<WagonLookupDto>> GetActiveWagonsAsync();
    Task<IReadOnlyList<StatusLevel1LookupDto>> GetStatusLevel1Async(string status);
    Task<IReadOnlyList<StatusLevel2LookupDto>> GetStatusLevel2Async(int statusLevel1Id);
    Task<IReadOnlyList<StatusLevel3LookupDto>> GetStatusLevel3Async(int statusLevel2Id);
    Task<IReadOnlyList<StationLookupDto>> GetActiveStationsAsync();
    Task<IReadOnlyList<RouteLookupDto>> GetActiveRoutesAsync();
    Task<IReadOnlyList<LookupItemDto>> GetActiveContractorsAsync();
    Task<IReadOnlyList<LookupItemDto>> GetActiveCompanyRolesAsync();
    Task<IReadOnlyList<LookupItemDto>> GetActiveExactLocationsAsync();
}
