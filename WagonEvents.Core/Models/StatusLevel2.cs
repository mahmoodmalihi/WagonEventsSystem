namespace WagonEvents.Core.Models;

public class StatusLevel2 : MasterDataEntity
{
    public int StatusLevel1Id { get; set; }

    public StatusLevel1? StatusLevel1 { get; set; }
}
