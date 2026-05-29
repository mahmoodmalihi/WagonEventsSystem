using ClosedXML.Excel;
using WagonEvents.Core.DTOs;

namespace WagonEvents.App.Services;

/// <summary>
/// سرویس خروجی اکسل با استفاده از ClosedXML
/// </summary>
public class ExcelExportService : IExcelExportService
{
    public void ExportWagonEvents(IEnumerable<WagonEventDto> events, string filePath)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("رویدادهای واگن");

        // سرستون‌ها به فارسی
        worksheet.Cell(1, 1).Value = "ردیف";
        worksheet.Cell(1, 2).Value = "تاریخ رویداد";
        worksheet.Cell(1, 3).Value = "شماره واگن";
        worksheet.Cell(1, 4).Value = "وضعیت";
        worksheet.Cell(1, 5).Value = "نقش شرکت پیمانکار";
        worksheet.Cell(1, 6).Value = "کد مسیر";
        worksheet.Cell(1, 7).Value = "ایستگاه مبدا";
        worksheet.Cell(1, 8).Value = "ایستگاه مقصد";
        worksheet.Cell(1, 9).Value = "مسافت (کیلومتر)";
        worksheet.Cell(1, 10).Value = "توضیحات";
        worksheet.Cell(1, 11).Value = "تاریخ ایجاد";

        // استایل سرستون
        var headerRow = worksheet.Row(1);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;

        int row = 2;
        int index = 1;
        foreach (var e in events)
        {
            worksheet.Cell(row, 1).Value = index++;
            worksheet.Cell(row, 2).Value = e.EventDatePersian;
            worksheet.Cell(row, 3).Value = e.WagonNumber;
            worksheet.Cell(row, 4).Value = e.Status == "Active" ? "فعال" : "متوقف";
            worksheet.Cell(row, 5).Value = e.CompanyContractorRole;
            worksheet.Cell(row, 6).Value = e.RouteCode?.ToString() ?? string.Empty;
            worksheet.Cell(row, 7).Value = e.FromStation ?? string.Empty;
            worksheet.Cell(row, 8).Value = e.ToStation ?? string.Empty;
            worksheet.Cell(row, 9).Value = e.DistanceKm;
            worksheet.Cell(row, 10).Value = e.Description ?? string.Empty;
            worksheet.Cell(row, 11).Value = e.CreatedAtPersian;
            row++;
        }

        worksheet.Columns().AdjustToContents();
        workbook.SaveAs(filePath);
    }
}
