using System.ComponentModel.DataAnnotations;

namespace WagonEvents.Core.Models;

/// <summary>
/// مدل رویداد واگن
/// </summary>
public class WagonEvent
{
    [Key]
    public int EventId { get; set; }

    /// <summary>تاریخ رویداد (میلادی - ذخیره در دیتابیس)</summary>
    public DateTime EventDate { get; set; }

    /// <summary>شماره واگن</summary>
    public string WagonNumber { get; set; } = string.Empty;

    public int? WagonId { get; set; }

    /// <summary>نوع واگن</summary>
    public string? WagonType { get; set; }

    public int? WagonTypeId { get; set; }

    /// <summary>وضعیت</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>زیروضعیت 1</summary>
    public string StatusSub1 { get; set; } = string.Empty;

    public int? StatusLevel1Id { get; set; }

    /// <summary>زیروضعیت 2</summary>
    public string StatusSub2 { get; set; } = string.Empty;

    public int? StatusLevel2Id { get; set; }

    /// <summary>زیروضعیت 3</summary>
    public string StatusSub3 { get; set; } = string.Empty;

    public int? StatusLevel3Id { get; set; }

    /// <summary>موقعیت 1</summary>
    public string? Location1 { get; set; }

    /// <summary>موقعیت 2</summary>
    public string? Location2 { get; set; }

    /// <summary>موقعیت 3</summary>
    public string? Location3 { get; set; }

    public int? ExactLocationId { get; set; }

    /// <summary>کد مسیر</summary>
    public int? RouteCode { get; set; }

    public int? RouteId { get; set; }

    /// <summary>ایستگاه مبدا</summary>
    public string? FromStation { get; set; }

    public int? FromStationId { get; set; }

    /// <summary>ایستگاه مقصد</summary>
    public string? ToStation { get; set; }

    public int? ToStationId { get; set; }

    /// <summary>مسافت (کیلومتر)</summary>
    public int DistanceKm { get; set; }

    /// <summary>نام شرکت پیمانکار</summary>
    public string? CompanyContractor { get; set; }

    public int? ContractorId { get; set; }

    /// <summary>نقش شرکت پیمانکار</summary>
    public string CompanyContractorRole { get; set; } = string.Empty;

    public int? CompanyRoleId { get; set; }

    /// <summary>ایجاد کننده</summary>
    public string? CreatedBy { get; set; }

    /// <summary>تاریخ ایجاد</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>تاریخ آخرین ویرایش</summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>توضیحات</summary>
    public string? Description { get; set; }

    /// <summary>نسخه ردیف (RowVersion)</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
