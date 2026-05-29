namespace WagonEvents.Core.Models;

/// <summary>
/// کلاس پایه برای اطلاعات پایه
/// </summary>
public abstract class MasterDataEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
