using WagonEvents.Core.Common;
using WagonEvents.Core.DTOs;

namespace WagonEvents.Data.Services;

public interface IRouteService
{
    Task<RouteLookupDto?> GetByRouteCodeAsync(int routeCode);
    Task<OperationResult> ValidateRouteAsync(int routeCode, int fromStationId, int toStationId, int distanceKm, int? routeId = null);
}
