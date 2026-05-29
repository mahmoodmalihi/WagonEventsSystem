using WagonEvents.Core.DTOs;
using WagonEvents.Core.Models;

namespace WagonEvents.Data.Services;

public interface IPlanningService
{
    Task<IReadOnlyList<RailwayMovementRequest>> GetRailwayMovementRequestsAsync();
    Task<RailwayMovementRequest> SaveRailwayMovementRequestAsync(RailwayMovementRequest request);
    Task<IReadOnlyList<MovementPlan>> GetPendingMovementPlansAsync(DateTime upToDate);
    Task<IReadOnlyList<PlanningCartableItemDto>> GetCartableAsync(DateTime upToDate);
    Task<int> ConfirmMovementPlansAsync(IEnumerable<int> ids);
    Task<int> ConvertConfirmedMovementPlansAsync(IEnumerable<int> ids);
    Task<int> GenerateCatchUpPlansAsync(DateTime upToDate);
}
