namespace WagonEvents.Core.Models;

public class SampleDataRun
{
    public int Id { get; set; }

    public string SeedKey { get; set; } = string.Empty;

    public int PersianYear { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }
}
