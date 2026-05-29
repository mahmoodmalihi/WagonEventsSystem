using WagonEvents.Core.DTOs;

namespace WagonEvents.App.Services;

/// <summary>
/// اینترفیس سرویس خروجی اکسل
/// </summary>
public interface IExcelExportService
{
    /// <summary>
    /// خروجی اکسل از لیست رویدادهای واگن
    /// </summary>
    void ExportWagonEvents(IEnumerable<WagonEventDto> events, string filePath);
}
