using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Common;
using WagonEvents.Core.Models;
using WagonEvents.Core.Validation;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

public class PlanningOperationsService : IPlanningOperationsService
{
    private readonly AppDbContext _context;
    private readonly IWagonAvailabilityService _availabilityService;

    public PlanningOperationsService(AppDbContext context, IWagonAvailabilityService availabilityService)
    {
        _context = context;
        _availabilityService = availabilityService;
    }

    public async Task<OperationResult<FleetAllocation>> SaveAllocationAsync(FleetAllocation allocation, DateTime planDate)
    {
        if (allocation.WagonId <= 0)
            return OperationResult<FleetAllocation>.Failure("انتخاب واگن الزامی است.");

        var availability = await _availabilityService.GetAvailabilityAsync(allocation.WagonId, planDate);
        if (!availability.IsAvailable && !allocation.IsReserve)
            return OperationResult<FleetAllocation>.Failure(availability.Reason);

        allocation.CreatedAt = allocation.CreatedAt == default ? DateTime.UtcNow : allocation.CreatedAt;
        if (allocation.IsReserve)
        {
            allocation.AllocationType = "رزرو";
            allocation.AllocationStatus = "رزرو";
        }
        else if (allocation.IsReplacement)
        {
            allocation.AllocationType = "جایگزین";
            allocation.AllocationStatus = "جایگزین";
        }
        else
        {
            allocation.AllocationType = string.IsNullOrWhiteSpace(allocation.AllocationType) ? "اصلی" : allocation.AllocationType;
            allocation.AllocationStatus = string.IsNullOrWhiteSpace(allocation.AllocationStatus) ? "پیشنهادی" : allocation.AllocationStatus;
        }

        _context.FleetAllocations.Add(allocation);
        await _context.SaveChangesAsync();
        return OperationResult<FleetAllocation>.Success(allocation);
    }

    public async Task<OperationResult<WagonRentalPlan>> SaveRentalPlanAsync(WagonRentalPlan plan)
    {
        if (plan.WagonId is null or <= 0)
            return OperationResult<WagonRentalPlan>.Failure("انتخاب واگن الزامی است.");
        if (plan.RentalTypeId is null or <= 0 || string.IsNullOrWhiteSpace(plan.RentalTypeSnapshot))
            return OperationResult<WagonRentalPlan>.Failure("نوع اجاره الزامی است.");
        if (plan.RentalDirection is not ("In" or "Out"))
            return OperationResult<WagonRentalPlan>.Failure("جهت اجاره معتبر نیست.");
        if (plan.StartDate > plan.EndDate)
            return OperationResult<WagonRentalPlan>.Failure("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");
        if (plan.OwnerCompanyId.HasValue && plan.RenterCompanyId.HasValue && plan.OwnerCompanyId == plan.RenterCompanyId)
            return OperationResult<WagonRentalPlan>.Failure("مالک و اجاره‌کننده نمی‌توانند یکسان باشند.");
        if (!string.IsNullOrWhiteSpace(plan.OwnerCompanySnapshot) &&
            !string.IsNullOrWhiteSpace(plan.RenterCompanySnapshot) &&
            plan.OwnerCompanySnapshot == plan.RenterCompanySnapshot)
            return OperationResult<WagonRentalPlan>.Failure("مالک و اجاره‌کننده نمی‌توانند یکسان باشند.");

        plan.CreatedAt = plan.CreatedAt == default ? DateTime.UtcNow : plan.CreatedAt;
        _context.WagonRentalPlans.Add(plan);
        await _context.SaveChangesAsync();
        return OperationResult<WagonRentalPlan>.Success(plan);
    }

    public async Task<OperationResult<WagonEvent>> ConvertRentalPlanToEventAsync(int rentalPlanId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var plan = await _context.WagonRentalPlans.FirstOrDefaultAsync(x => x.Id == rentalPlanId);
        if (plan is null)
            return OperationResult<WagonEvent>.Failure("برنامه اجاره یافت نشد.");
        if (plan.IsConvertedToEvent)
            return OperationResult<WagonEvent>.Failure("این برنامه اجاره قبلاً به رویداد تبدیل شده است.");
        if (plan.RouteCode is null || string.IsNullOrWhiteSpace(plan.FromStationSnapshot) ||
            string.IsNullOrWhiteSpace(plan.ToStationSnapshot) || plan.DistanceKm <= 0)
            return OperationResult<WagonEvent>.Failure("برای تبدیل اجاره به رویداد، اطلاعات مسیر الزامی است.");

        var wagonEvent = new WagonEvent
        {
            EventDate = plan.StartDate,
            WagonId = plan.WagonId,
            WagonNumber = plan.WagonNumberSnapshot,
            WagonType = plan.WagonTypeSnapshot,
            RouteId = plan.RouteId,
            RouteCode = plan.RouteCode,
            FromStationId = plan.FromStationId,
            ToStationId = plan.ToStationId,
            FromStation = plan.FromStationSnapshot,
            ToStation = plan.ToStationSnapshot,
            DistanceKm = plan.DistanceKm,
            ContractorId = plan.RentalDirection == "In" ? plan.OwnerCompanyId : plan.RenterCompanyId,
            CompanyContractor = plan.RentalDirection == "In" ? plan.OwnerCompanySnapshot : plan.RenterCompanySnapshot,
            CompanyContractorRole = "بهره بردار",
            Status = "Active",
            StatusSub1 = "اجاره",
            StatusSub2 = "اجاره",
            StatusSub3 = "اجاره",
            CreatedAt = DateTime.UtcNow,
            Description = (plan.RentalDirection == "In" ? "اجاره دریافتی توسط نورالرضا. " : "اجاره واگذاری توسط نورالرضا. ") + plan.Description
        };

        var validation = WagonEventValidator.Validate(wagonEvent);
        if (!validation.IsValid)
            return OperationResult<WagonEvent>.Failure(validation.ErrorMessage);

        _context.WagonEvents.Add(wagonEvent);
        await _context.SaveChangesAsync();
        plan.IsConvertedToEvent = true;
        plan.ConvertedEventId = wagonEvent.EventId;
        plan.RentalStatus = "تبدیل شده به رویداد";
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return OperationResult<WagonEvent>.Success(wagonEvent);
    }

    public async Task<OperationResult<WagonMaintenancePlan>> SaveMaintenancePlanAsync(WagonMaintenancePlan plan)
    {
        if (plan.WagonId <= 0)
            return OperationResult<WagonMaintenancePlan>.Failure("انتخاب واگن الزامی است.");
        if (plan.StartDate > plan.EndDate)
            return OperationResult<WagonMaintenancePlan>.Failure("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");
        if (string.IsNullOrWhiteSpace(plan.StatusSub1) || string.IsNullOrWhiteSpace(plan.StatusSub2) || string.IsNullOrWhiteSpace(plan.StatusSub3))
            return OperationResult<WagonMaintenancePlan>.Failure("تکمیل سلسله‌مراتب وضعیت تعمیرات الزامی است.");

        plan.CreatedAt = plan.CreatedAt == default ? DateTime.UtcNow : plan.CreatedAt;
        _context.WagonMaintenancePlans.Add(plan);
        await _context.SaveChangesAsync();
        return OperationResult<WagonMaintenancePlan>.Success(plan);
    }

    public async Task<OperationResult<WagonEvent>> ConvertMaintenancePlanToStopEventAsync(int maintenancePlanId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var plan = await _context.WagonMaintenancePlans.FirstOrDefaultAsync(x => x.Id == maintenancePlanId);
        if (plan is null)
            return OperationResult<WagonEvent>.Failure("برنامه تعمیرات یافت نشد.");
        if (plan.IsConvertedToEvent)
            return OperationResult<WagonEvent>.Failure("این برنامه تعمیرات قبلاً به رویداد تبدیل شده است.");

        var wagonEvent = new WagonEvent
        {
            EventDate = plan.StartDate,
            WagonId = plan.WagonId,
            WagonNumber = plan.WagonNumberSnapshot,
            WagonType = plan.WagonTypeSnapshot,
            Status = "Stop",
            StatusSub1 = plan.StatusSub1,
            StatusSub2 = plan.StatusSub2,
            StatusSub3 = plan.StatusSub3,
            Location1 = plan.Location1,
            Location2 = plan.Location2,
            Location3 = plan.Location3,
            ContractorId = plan.ContractorId,
            CompanyContractor = plan.ContractorSnapshot,
            CompanyContractorRole = "تعمیرات",
            RouteCode = null,
            FromStation = null,
            ToStation = null,
            DistanceKm = 0,
            CreatedAt = DateTime.UtcNow,
            Description = "تبدیل از برنامه تعمیرات و خواب واگن. " + plan.Description
        };

        var validation = WagonEventValidator.Validate(wagonEvent);
        if (!validation.IsValid)
            return OperationResult<WagonEvent>.Failure(validation.ErrorMessage);

        _context.WagonEvents.Add(wagonEvent);
        await _context.SaveChangesAsync();
        plan.IsConvertedToEvent = true;
        plan.ConvertedEventId = wagonEvent.EventId;
        plan.MaintenanceStatus = "تبدیل شده به رویداد";
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return OperationResult<WagonEvent>.Success(wagonEvent);
    }

    public async Task<OperationResult<WagonDetachment>> RegisterDetachmentAsync(WagonDetachment detachment, bool createStopEvent)
    {
        if (detachment.WagonId <= 0)
            return OperationResult<WagonDetachment>.Failure("انتخاب واگن الزامی است.");
        if (string.IsNullOrWhiteSpace(detachment.DetachReason))
            return OperationResult<WagonDetachment>.Failure("علت انفصال الزامی است.");

        await using var transaction = await _context.Database.BeginTransactionAsync();
        if (detachment.ReplacementWagonId.HasValue)
        {
            var availability = await _availabilityService.GetAvailabilityAsync(detachment.ReplacementWagonId.Value, detachment.DetachDate);
            if (!availability.IsAvailable)
                return OperationResult<WagonDetachment>.Failure("واگن جایگزین آماده تخصیص نیست: " + availability.Reason);
        }

        detachment.CreatedAt = detachment.CreatedAt == default ? DateTime.UtcNow : detachment.CreatedAt;
        _context.WagonDetachments.Add(detachment);
        await _context.SaveChangesAsync();

        if (createStopEvent)
        {
            var stopEvent = new WagonEvent
            {
                EventDate = detachment.DetachDate,
                WagonId = detachment.WagonId,
                WagonNumber = detachment.WagonNumberSnapshot,
                Status = "Stop",
                StatusSub1 = "غیر فنی",
                StatusSub2 = "غیر برنامه‌ای",
                StatusSub3 = "انفصال از رام",
                Location3 = detachment.DetachStationSnapshot ?? detachment.DetachLocation,
                CompanyContractorRole = "بهره بردار",
                DistanceKm = 0,
                CreatedAt = DateTime.UtcNow,
                Description = "توقف ناشی از انفصال. " + detachment.Description
            };

            var validation = WagonEventValidator.Validate(stopEvent);
            if (!validation.IsValid)
                return OperationResult<WagonDetachment>.Failure(validation.ErrorMessage);

            _context.WagonEvents.Add(stopEvent);
            await _context.SaveChangesAsync();
            detachment.CreatedStopEventId = stopEvent.EventId;
        }

        if (detachment.ReplacementWagonId.HasValue && detachment.MovementPlanId.HasValue)
        {
            _context.MovementPlanExceptions.Add(new MovementPlanException
            {
                MovementPlanId = detachment.MovementPlanId.Value,
                ExceptionType = "جایگزینی واگن",
                OldValue = detachment.WagonNumberSnapshot,
                NewValue = detachment.ReplacementWagonNumberSnapshot,
                CreatedAt = DateTime.UtcNow,
                Description = detachment.Description
            });
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return OperationResult<WagonDetachment>.Success(detachment);
    }
}
