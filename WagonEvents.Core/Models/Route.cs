namespace WagonEvents.Core.Models;

public class Route : MasterDataEntity
{
    public int RouteCode { get; set; }

    public int FromStationId { get; set; }

    public Station? FromStation { get; set; }

    public int ToStationId { get; set; }

    public Station? ToStation { get; set; }

    public int DistanceKm { get; set; }
}
