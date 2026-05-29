namespace WagonEvents.Core.Models;

public class Wagon : MasterDataEntity
{
    public string WagonNumber { get; set; } = string.Empty;

    public int? WagonTypeId { get; set; }

    public string OwnershipType { get; set; } = "ملکی";

    public string OwnerCompanySnapshot { get; set; } = "نورالرضا";

    public WagonType? WagonType { get; set; }
}
