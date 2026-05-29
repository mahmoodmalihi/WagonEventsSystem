using WagonEvents.Core.Common;
using WagonEvents.Core.Models;

namespace WagonEvents.Data.Services;

public interface IPlanningOperationsService
{
    Task<OperationResult<FleetAllocation>> SaveAllocationAsync(FleetAllocation allocation, DateTime planDate);
    Task<OperationResult<WagonRentalPlan>> SaveRentalPlanAsync(WagonRentalPlan plan);
    Task<OperationResult<WagonEvent>> ConvertRentalPlanToEventAsync(int rentalPlanId);
    Task<OperationResult<WagonMaintenancePlan>> SaveMaintenancePlanAsync(WagonMaintenancePlan plan);
    Task<OperationResult<WagonEvent>> ConvertMaintenancePlanToStopEventAsync(int maintenancePlanId);
    Task<OperationResult<WagonDetachment>> RegisterDetachmentAsync(WagonDetachment detachment, bool createStopEvent);
}
