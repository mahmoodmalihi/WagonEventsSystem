namespace WagonEvents.Core.DTOs;

public class LookupItemDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class WagonLookupDto : LookupItemDto
{
    public string WagonNumber
    {
        get => Title;
        set => Title = value;
    }

    public int? WagonTypeId { get; set; }

    public string? WagonTypeTitle { get; set; }

    public string DisplayTitle => string.IsNullOrWhiteSpace(WagonTypeTitle)
        ? WagonNumber
        : $"{WagonNumber} - {WagonTypeTitle}";
}

public class StatusLevel1LookupDto : LookupItemDto
{
    public string Status { get; set; } = string.Empty;
}

public class StatusLevel2LookupDto : LookupItemDto
{
    public int StatusLevel1Id { get; set; }
}

public class StatusLevel3LookupDto : LookupItemDto
{
    public int StatusLevel2Id { get; set; }
}

public class StationLookupDto : LookupItemDto
{
    public string? Code { get; set; }

    public string DisplayTitle => string.IsNullOrWhiteSpace(Code)
        ? Title
        : $"{Title} - {Code}";
}

public class RouteLookupDto : LookupItemDto
{
    public int RouteCode { get; set; }

    public int FromStationId { get; set; }

    public string FromStationTitle { get; set; } = string.Empty;

    public int ToStationId { get; set; }

    public string ToStationTitle { get; set; } = string.Empty;

    public int DistanceKm { get; set; }

    public string DisplayTitle => $"{RouteCode} - {FromStationTitle} به {ToStationTitle}";
}

public class StatusOptionDto
{
    public string Value { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;
}
