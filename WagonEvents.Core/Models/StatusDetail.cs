using System.ComponentModel.DataAnnotations;

namespace WagonEvents.Core.Models;

/// <summary>
/// مدل جزئیات وضعیت
/// </summary>
public class StatusDetail
{
    [Key]
    public int Id { get; set; }

    /// <summary>وضعیت</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>وضعیت 2</summary>
    public string Status2 { get; set; } = string.Empty;

    /// <summary>شناسه اصلی</summary>
    public int MainId { get; set; }

    /// <summary>توضیحات اصلی</summary>
    public string MainDesc { get; set; } = string.Empty;

    /// <summary>شناسه جزئیات وضعیت</summary>
    public int StatusDetailId { get; set; }

    /// <summary>نام جزئیات</summary>
    public string DetailName { get; set; } = string.Empty;
}