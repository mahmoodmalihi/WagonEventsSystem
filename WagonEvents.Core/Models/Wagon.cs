namespace WagonEvents.Core.Models;

public class Wagon : MasterDataEntity
{
    public string WagonNumber { get; set; } = string.Empty;

    public int? WagonTypeId { get; set; }

    public WagonType? WagonType { get; set; }
}
