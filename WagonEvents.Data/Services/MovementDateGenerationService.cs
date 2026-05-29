using WagonEvents.Core.DTOs;

namespace WagonEvents.Data.Services;

public class MovementDateGenerationService : IMovementDateGenerationService
{
    public IReadOnlyList<DateTime> GenerateDates(MovementDateGenerationRequestDto request)
    {
        var dates = request.ProgramType switch
        {
            "SingleDate" => request.SingleDate.HasValue ? new[] { request.SingleDate.Value.Date } : Array.Empty<DateTime>(),
            "Extra" => request.SingleDate.HasValue ? new[] { request.SingleDate.Value.Date } : request.SelectedDates.Select(x => x.Date).ToArray(),
            "SelectedDates" => request.SelectedDates.Select(x => x.Date).ToArray(),
            "DateRange" or "DailyRecurrence" or "RoundTrip" => Range(request.StartDate, request.EndDate, 1),
            "EveryNDays" => Range(request.StartDate, request.EndDate, Math.Max(1, request.IntervalDays ?? 1)),
            "SpecificWeekDays" => SpecificWeekDays(request),
            _ => Array.Empty<DateTime>()
        };

        var excluded = request.ExcludedDates.Select(x => x.Date).ToHashSet();
        return dates
            .Select(x => x.Date)
            .Where(x => !excluded.Contains(x))
            .Distinct()
            .OrderBy(x => x)
            .ToList();
    }

    private static DateTime[] Range(DateTime? start, DateTime? end, int step)
    {
        if (!start.HasValue || !end.HasValue || start.Value.Date > end.Value.Date)
            return Array.Empty<DateTime>();

        var result = new List<DateTime>();
        for (var date = start.Value.Date; date <= end.Value.Date; date = date.AddDays(step))
            result.Add(date);
        return result.ToArray();
    }

    private static DateTime[] SpecificWeekDays(MovementDateGenerationRequestDto request)
    {
        if (!request.StartDate.HasValue || !request.EndDate.HasValue || string.IsNullOrWhiteSpace(request.SelectedWeekDays))
            return Array.Empty<DateTime>();

        var selected = request.SelectedWeekDays
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => Enum.TryParse<DayOfWeek>(x, true, out var day) ? day : (DayOfWeek?)null)
            .Where(x => x.HasValue)
            .Select(x => x!.Value)
            .ToHashSet();

        return Range(request.StartDate, request.EndDate, 1)
            .Where(x => selected.Contains(x.DayOfWeek))
            .ToArray();
    }
}
