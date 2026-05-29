using System.ComponentModel.DataAnnotations.Schema;
using WagonEvents.Core.Helpers;

namespace WagonEvents.Core.Models;

public class RailwayMovementRequest
{
    public int Id { get; set; }
    public DateTime RequestDate { get; set; }

    [NotMapped]
    public string RequestDatePersian => RequestDate == default ? string.Empty : PersianDateHelper.ToPersianDate(RequestDate);
    public string TrainNumber { get; set; } = string.Empty;
    public int RouteId { get; set; }
    public int RouteCode { get; set; }
    public int FromStationId { get; set; }
    public int ToStationId { get; set; }
    public string FromStationSnapshot { get; set; } = string.Empty;
    public string ToStationSnapshot { get; set; } = string.Empty;
    public int DistanceKm { get; set; }
    public TimeSpan DepartureTime { get; set; }
    public TimeSpan? ArrivalTime { get; set; }
    public int ArrivalDayOffset { get; set; }
    public int RequiredWagonCount { get; set; }
    public int? RequiredWagonTypeId { get; set; }
    public string? RequiredWagonTypeSnapshot { get; set; }
    public string RequestType { get; set; } = "عادی";
    public string RequestStatus { get; set; } = "دریافت شده";
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? Description { get; set; }
}

public class MovementProgram
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ProgramType { get; set; } = "SingleDate";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? SingleDate { get; set; }
    public int? IntervalDays { get; set; }
    public string? SelectedWeekDays { get; set; }
    public int? OperatorContractorId { get; set; }
    public string? OperatorContractorSnapshot { get; set; }
    public string ProgramStatus { get; set; } = "پیشنهادی";
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? Description { get; set; }
    public ICollection<MovementProgramDate> Dates { get; set; } = new List<MovementProgramDate>();
    public ICollection<MovementProgramLeg> Legs { get; set; } = new List<MovementProgramLeg>();
    public ICollection<MovementProgramWagon> Wagons { get; set; } = new List<MovementProgramWagon>();
}

public class MovementProgramDate
{
    public int Id { get; set; }
    public int MovementProgramId { get; set; }
    public DateTime DateValue { get; set; }
    public string DateType { get; set; } = "Selected";
    public DateTime CreatedAt { get; set; }
    public MovementProgram? MovementProgram { get; set; }
}

public class MovementProgramLeg
{
    public int Id { get; set; }
    public int MovementProgramId { get; set; }
    public int SequenceNo { get; set; }
    public string TrainNumber { get; set; } = string.Empty;
    public int RouteId { get; set; }
    public int RouteCode { get; set; }
    public int FromStationId { get; set; }
    public int ToStationId { get; set; }
    public string FromStationSnapshot { get; set; } = string.Empty;
    public string ToStationSnapshot { get; set; } = string.Empty;
    public int DistanceKm { get; set; }
    public int DepartureDayOffset { get; set; }
    public TimeSpan DepartureTime { get; set; }
    public int ArrivalDayOffset { get; set; }
    public TimeSpan ArrivalTime { get; set; }
    public string MovementStatusType { get; set; } = "فعال";
    public MovementProgram? MovementProgram { get; set; }
}

public class MovementProgramWagon
{
    public int Id { get; set; }
    public int MovementProgramId { get; set; }
    public int WagonId { get; set; }
    public string WagonNumberSnapshot { get; set; } = string.Empty;
    public string? WagonTypeSnapshot { get; set; }
    public DateTime? ActiveFromDate { get; set; }
    public DateTime? ActiveToDate { get; set; }
    public bool IsActive { get; set; } = true;
    public MovementProgram? MovementProgram { get; set; }
}

public class MovementPlan
{
    public int Id { get; set; }
    public int? MovementProgramId { get; set; }
    public int? RailwayMovementRequestId { get; set; }
    public int? MovementProgramLegId { get; set; }
    public DateTime PlanDate { get; set; }
    public DateTime? BaseDate { get; set; }
    public int WagonId { get; set; }
    public string WagonNumberSnapshot { get; set; } = string.Empty;
    public string? WagonTypeSnapshot { get; set; }
    public string TrainNumber { get; set; } = string.Empty;
    public int RouteId { get; set; }
    public int RouteCode { get; set; }
    public int FromStationId { get; set; }
    public int ToStationId { get; set; }
    public string FromStationSnapshot { get; set; } = string.Empty;
    public string ToStationSnapshot { get; set; } = string.Empty;
    public int DistanceKm { get; set; }
    public DateTime DepartureDate { get; set; }
    public TimeSpan DepartureTime { get; set; }
    public DateTime? ArrivalDate { get; set; }
    public TimeSpan? ArrivalTime { get; set; }
    public int? ContractorId { get; set; }
    public string? ContractorSnapshot { get; set; }
    public string MovementStatusType { get; set; } = "فعال";
    public string AllocationType { get; set; } = "اصلی";
    public string PlanStatus { get; set; } = "پیشنهادی";
    public bool IsConfirmed { get; set; }
    public bool IsConvertedToEvent { get; set; }
    public int? ConvertedEventId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? Description { get; set; }
}

public class MovementPlanException
{
    public int Id { get; set; }
    public int MovementPlanId { get; set; }
    public string ExceptionType { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
}

public class FleetAllocation
{
    public int Id { get; set; }
    public int? RailwayMovementRequestId { get; set; }
    public int? MovementProgramId { get; set; }
    public int? MovementPlanId { get; set; }
    public int WagonId { get; set; }
    public string WagonNumberSnapshot { get; set; } = string.Empty;
    public string? WagonTypeSnapshot { get; set; }
    public string AllocationType { get; set; } = "اصلی";
    public string AllocationStatus { get; set; } = "پیشنهادی";
    public int? ReplacedWagonId { get; set; }
    public bool IsReserve { get; set; }
    public bool IsReplacement { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? Description { get; set; }
}

public class RentalType
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Direction { get; set; } = "In";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class WagonRentalPlan
{
    public int Id { get; set; }
    public string RentalDirection { get; set; } = "In";
    public int? RentalTypeId { get; set; }
    public string RentalTypeSnapshot { get; set; } = string.Empty;
    public int? WagonId { get; set; }
    public string WagonNumberSnapshot { get; set; } = string.Empty;
    public string? WagonTypeSnapshot { get; set; }
    public int? OwnerCompanyId { get; set; }
    public string? OwnerCompanySnapshot { get; set; }
    public int? RenterCompanyId { get; set; }
    public string? RenterCompanySnapshot { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? RouteId { get; set; }
    public int? RouteCode { get; set; }
    public int? FromStationId { get; set; }
    public int? ToStationId { get; set; }
    public string? FromStationSnapshot { get; set; }
    public string? ToStationSnapshot { get; set; }
    public int DistanceKm { get; set; }
    public string? TrainNumber { get; set; }
    public string RentalStatus { get; set; } = "پیشنهادی";
    public bool IsConvertedToEvent { get; set; }
    public int? ConvertedEventId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? Description { get; set; }
}

public class WagonMaintenancePlan
{
    public int Id { get; set; }
    public int WagonId { get; set; }
    public string WagonNumberSnapshot { get; set; } = string.Empty;
    public string? WagonTypeSnapshot { get; set; }
    public string MaintenanceType { get; set; } = "برنامه‌ای";
    public string StatusSub1 { get; set; } = string.Empty;
    public string StatusSub2 { get; set; } = string.Empty;
    public string StatusSub3 { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Location1 { get; set; }
    public string? Location2 { get; set; }
    public string? Location3 { get; set; }
    public int? ContractorId { get; set; }
    public string? ContractorSnapshot { get; set; }
    public string MaintenanceStatus { get; set; } = "برنامه‌ریزی‌شده";
    public bool IsConvertedToEvent { get; set; }
    public int? ConvertedEventId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? Description { get; set; }
}

public class WagonDetachment
{
    public int Id { get; set; }
    public int? FleetAllocationId { get; set; }
    public int? MovementPlanId { get; set; }
    public int WagonId { get; set; }
    public string WagonNumberSnapshot { get; set; } = string.Empty;
    public DateTime DetachDate { get; set; }
    public int? DetachStationId { get; set; }
    public string? DetachStationSnapshot { get; set; }
    public string? DetachLocation { get; set; }
    public string DetachReason { get; set; } = string.Empty;
    public bool IsPlanned { get; set; }
    public int? ReplacementWagonId { get; set; }
    public string? ReplacementWagonNumberSnapshot { get; set; }
    public int? CreatedStopEventId { get; set; }
    public int? CreatedReplacementEventId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? Description { get; set; }
}
