namespace WagonEvents.Core.DTOs;

public class MovementDateGenerationRequestDto
{
    public string ProgramType { get; set; } = "SingleDate";
    public DateTime? SingleDate { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? IntervalDays { get; set; }
    public string? SelectedWeekDays { get; set; }
    public IReadOnlyCollection<DateTime> SelectedDates { get; set; } = Array.Empty<DateTime>();
    public IReadOnlyCollection<DateTime> ExcludedDates { get; set; } = Array.Empty<DateTime>();
}

public class MovementPlanPreviewDto
{
    public DateTime PlanDate { get; set; }
    public string PlanDatePersian { get; set; } = string.Empty;
    public string PersianWeekDay { get; set; } = string.Empty;
    public string TrainNumber { get; set; } = string.Empty;
    public int WagonId { get; set; }
    public string WagonNumber { get; set; } = string.Empty;
    public string? WagonType { get; set; }
    public int RouteCode { get; set; }
    public string FromStation { get; set; } = string.Empty;
    public string ToStation { get; set; } = string.Empty;
    public TimeSpan DepartureTime { get; set; }
    public TimeSpan? ArrivalTime { get; set; }
    public int DistanceKm { get; set; }
    public string CheckStatus { get; set; } = "معتبر";
    public string ConflictMessage { get; set; } = string.Empty;
}

public class WagonAvailabilityDto
{
    public int WagonId { get; set; }
    public string WagonNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "نامشخص";
    public bool IsAvailable { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class PlanningCartableItemDto
{
    public string SourceType { get; set; } = string.Empty;
    public int SourceId { get; set; }
    public DateTime Date { get; set; }
    public string DatePersian { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
