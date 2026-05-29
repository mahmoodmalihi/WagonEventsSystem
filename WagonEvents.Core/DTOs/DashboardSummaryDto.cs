namespace WagonEvents.Core.DTOs;

public class DashboardSummaryDto
{
    public int TotalFleetWagons { get; set; }
    public int WagonsWithTodayEvents { get; set; }
    public int ActiveToday { get; set; }
    public int RentalToday { get; set; }
    public int StoppedToday { get; set; }
    public int TechnicalStopToday { get; set; }
    public int NonTechnicalStopToday { get; set; }
    public int WagonsWithoutTodayEvents { get; set; }
    public int ActiveRoutesToday { get; set; }
    public int TotalDistanceKmToday { get; set; }
}
