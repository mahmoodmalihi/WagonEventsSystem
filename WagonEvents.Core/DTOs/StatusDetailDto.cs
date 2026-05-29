namespace WagonEvents.Core.DTOs;

/// <summary>
/// DTO جزئیات وضعیت
/// </summary>
public class StatusDetailDto
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Status2 { get; set; } = string.Empty;
    public int MainId { get; set; }
    public string MainDesc { get; set; } = string.Empty;
    public int StatusDetailId { get; set; }
    public string DetailName { get; set; } = string.Empty;
}
