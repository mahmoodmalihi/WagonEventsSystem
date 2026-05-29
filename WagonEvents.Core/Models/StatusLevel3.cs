namespace WagonEvents.Core.Models;

public class StatusLevel3 : MasterDataEntity
{
    public int StatusLevel2Id { get; set; }

    public StatusLevel2? StatusLevel2 { get; set; }
}
