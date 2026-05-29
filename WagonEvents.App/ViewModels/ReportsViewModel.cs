using System.Collections.ObjectModel;
using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.DTOs.Reports;
using WagonEvents.Core.Helpers;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

/// <summary>
/// ViewModel گزارش‌ها
/// </summary>
public partial class ReportsViewModel : ViewModelBase
{
    private readonly IReportService _reportService;
    private readonly IMasterDataService _masterDataService;

    [ObservableProperty]
    private int selectedReportIndex;

    [ObservableProperty]
    private DateTime? dailyDate;

    [ObservableProperty]
    private string dailyStatus = string.Empty;

    [ObservableProperty]
    private string dailyContractor = string.Empty;

    [ObservableProperty]
    private int dailyActiveCount;

    [ObservableProperty]
    private int dailyStopCount;

    [ObservableProperty]
    private ObservableCollection<ReportCountDto> dailyStatusSub1Counts = new();

    [ObservableProperty]
    private ObservableCollection<ReportCountDto> dailyStatusSub2Counts = new();

    [ObservableProperty]
    private ObservableCollection<ReportCountDto> dailyStatusSub3Counts = new();

    [ObservableProperty]
    private string historyWagonNumber = string.Empty;

    [ObservableProperty]
    private DateTime? historyFromDate;

    [ObservableProperty]
    private DateTime? historyToDate;

    [ObservableProperty]
    private ObservableCollection<WagonHistoryReportItemDto> wagonHistoryItems = new();

    [ObservableProperty]
    private string contractorName = string.Empty;

    [ObservableProperty]
    private DateTime? contractorFromDate;

    [ObservableProperty]
    private DateTime? contractorToDate;

    [ObservableProperty]
    private ObservableCollection<ContractorReportItemDto> contractorItems = new();

    [ObservableProperty]
    private string routeCode = string.Empty;

    [ObservableProperty]
    private int? selectedRouteCode;

    [ObservableProperty]
    private string routeFromStation = string.Empty;

    [ObservableProperty]
    private string routeToStation = string.Empty;

    [ObservableProperty]
    private DateTime? routeFromDate;

    [ObservableProperty]
    private DateTime? routeToDate;

    [ObservableProperty]
    private ObservableCollection<RouteMovementReportItemDto> routeMovementItems = new();

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public ObservableCollection<string> StatusList { get; } = new() { string.Empty, "Active", "Stop" };

    public ObservableCollection<StatusOptionDto> StatusOptions { get; } = new()
    {
        new() { Value = string.Empty, Title = "همه" },
        new() { Value = "Active", Title = "فعال" },
        new() { Value = "Stop", Title = "متوقف" }
    };

    public ObservableCollection<WagonLookupDto> Wagons { get; } = new();
    public ObservableCollection<LookupItemDto> WagonTypes { get; } = new();
    public ObservableCollection<RouteLookupDto> Routes { get; } = new();
    public ObservableCollection<StationLookupDto> Stations { get; } = new();
    public ObservableCollection<LookupItemDto> Contractors { get; } = new();
    public ObservableCollection<LookupItemDto> CompanyRoles { get; } = new();

    public ReportsViewModel(IReportService reportService, IMasterDataService masterDataService)
    {
        _reportService = reportService;
        _masterDataService = masterDataService;
    }

    [RelayCommand]
    public async Task LoadLookupsAsync()
    {
        IsBusy = true;
        BusyMessage = "در حال بارگذاری فهرست‌ها...";
        try
        {
            Fill(Wagons, await _masterDataService.GetActiveWagonsAsync());
            Fill(WagonTypes, await _masterDataService.GetActiveWagonTypesAsync());
            Fill(Routes, await _masterDataService.GetActiveRoutesAsync());
            Fill(Stations, await _masterDataService.GetActiveStationsAsync());
            Fill(Contractors, await _masterDataService.GetActiveContractorsAsync());
            Fill(CompanyRoles, await _masterDataService.GetActiveCompanyRolesAsync());
        }
        catch (Exception ex)
        {
            StatusMessage = GetFriendlyErrorMessage(ex);
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    [RelayCommand]
    private async Task LoadDailyStatusAsync()
    {
        await RunReportAsync(async () =>
        {
            var result = await _reportService.GetDailyStatusReportAsync(new DailyStatusReportFilterDto
            {
                DatePersian = DailyDate.HasValue ? PersianDateHelper.ToPersianDate(DailyDate.Value) : null,
                Status = DailyStatus,
                Contractor = DailyContractor
            });

            if (!result.IsSuccess || result.Data is null)
            {
                StatusMessage = result.ErrorMessage ?? "خطا در دریافت گزارش روزانه.";
                return;
            }

            DailyActiveCount = result.Data.ActiveCount;
            DailyStopCount = result.Data.StopCount;
            DailyStatusSub1Counts = new ObservableCollection<ReportCountDto>(result.Data.StatusSub1Counts);
            DailyStatusSub2Counts = new ObservableCollection<ReportCountDto>(result.Data.StatusSub2Counts);
            DailyStatusSub3Counts = new ObservableCollection<ReportCountDto>(result.Data.StatusSub3Counts);
            StatusMessage = "گزارش روزانه به‌روزرسانی شد.";
        });
    }

    [RelayCommand]
    private async Task LoadWagonHistoryAsync()
    {
        if (!ValidateDateRange(HistoryFromDate, HistoryToDate))
            return;

        await RunReportAsync(async () =>
        {
            var result = await _reportService.GetWagonHistoryReportAsync(new WagonHistoryReportFilterDto
            {
                WagonNumber = HistoryWagonNumber,
                FromDatePersian = ToPersianDateOrNull(HistoryFromDate),
                ToDatePersian = ToPersianDateOrNull(HistoryToDate)
            });

            if (!result.IsSuccess || result.Data is null)
            {
                StatusMessage = result.ErrorMessage ?? "خطا در دریافت سوابق واگن.";
                return;
            }

            WagonHistoryItems = new ObservableCollection<WagonHistoryReportItemDto>(result.Data);
            StatusMessage = $"{WagonHistoryItems.Count} ردیف نمایش داده شد.";
        });
    }

    [RelayCommand]
    private async Task LoadContractorAsync()
    {
        if (!ValidateDateRange(ContractorFromDate, ContractorToDate))
            return;

        await RunReportAsync(async () =>
        {
            var result = await _reportService.GetContractorReportAsync(new ContractorReportFilterDto
            {
                Contractor = ContractorName,
                FromDatePersian = ToPersianDateOrNull(ContractorFromDate),
                ToDatePersian = ToPersianDateOrNull(ContractorToDate)
            });

            if (!result.IsSuccess || result.Data is null)
            {
                StatusMessage = result.ErrorMessage ?? "خطا در دریافت گزارش پیمانکاران.";
                return;
            }

            ContractorItems = new ObservableCollection<ContractorReportItemDto>(result.Data);
            StatusMessage = $"{ContractorItems.Count} ردیف نمایش داده شد.";
        });
    }

    [RelayCommand]
    private async Task LoadRouteMovementAsync()
    {
        if (!ValidateDateRange(RouteFromDate, RouteToDate))
            return;

        var parsedRouteCode = SelectedRouteCode;

        await RunReportAsync(async () =>
        {
            var result = await _reportService.GetRouteMovementReportAsync(new RouteMovementReportFilterDto
            {
                RouteCode = parsedRouteCode,
                FromStation = RouteFromStation,
                ToStation = RouteToStation,
                FromDatePersian = ToPersianDateOrNull(RouteFromDate),
                ToDatePersian = ToPersianDateOrNull(RouteToDate)
            });

            if (!result.IsSuccess || result.Data is null)
            {
                StatusMessage = result.ErrorMessage ?? "خطا در دریافت گزارش مسیرهای حرکتی.";
                return;
            }

            RouteMovementItems = new ObservableCollection<RouteMovementReportItemDto>(result.Data);
            StatusMessage = $"{RouteMovementItems.Count} ردیف نمایش داده شد.";
        });
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var dialog = new SaveFileDialog
        {
            Title = "ذخیره خروجی اکسل",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = "گزارش_رویدادهای_واگن.xlsx"
        };

        if (dialog.ShowDialog() != true)
            return;

        using var workbook = new XLWorkbook();
        switch (SelectedReportIndex)
        {
            case 0:
                ExportDailyStatus(workbook);
                break;
            case 1:
                ExportWagonHistory(workbook);
                break;
            case 2:
                ExportContractor(workbook);
                break;
            case 3:
                ExportRouteMovement(workbook);
                break;
        }

        workbook.SaveAs(dialog.FileName);
        StatusMessage = "خروجی اکسل ذخیره شد.";
    }

    private async Task RunReportAsync(Func<Task> action)
    {
        IsBusy = true;
        BusyMessage = "در حال تهیه گزارش...";
        StatusMessage = string.Empty;
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            StatusMessage = GetFriendlyErrorMessage(ex);
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    private bool ValidateDateRange(DateTime? fromDate, DateTime? toDate)
    {
        if (!fromDate.HasValue || !toDate.HasValue)
            return true;

        if (toDate.Value.Date >= fromDate.Value.Date)
            return true;

        StatusMessage = "تاریخ پایان نمی‌تواند قبل از تاریخ شروع باشد.";
        return false;
    }

    private static string? ToPersianDateOrNull(DateTime? date) =>
        date.HasValue ? PersianDateHelper.ToPersianDate(date.Value) : null;

    private static void Fill<T>(ObservableCollection<T> target, IReadOnlyList<T> source)
    {
        target.Clear();
        foreach (var item in source)
            target.Add(item);
    }

    private static string GetFriendlyErrorMessage(Exception ex)
    {
        var message = ex.GetBaseException().Message;
        if (message.Contains("Invalid object name", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("no such table", StringComparison.OrdinalIgnoreCase))
            return "جدول‌های اطلاعات پایه یا رویدادها در دیتابیس وجود ندارند. ابتدا از صفحه تنظیمات دیتابیس گزینه ایجاد / بروزرسانی جداول را اجرا کنید.";

        if (message.Contains("login failed", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("network-related", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("server was not found", StringComparison.OrdinalIgnoreCase))
            return "اتصال به دیتابیس برقرار نشد. لطفاً تنظیمات دیتابیس را بررسی کنید.";

        return $"خطا در بارگذاری گزارش‌ها: {message}";
    }

    private void ExportDailyStatus(XLWorkbook workbook)
    {
        var worksheet = CreateWorksheet(workbook, "گزارش روزانه وضعیت واگن‌ها");
        worksheet.Cell(1, 1).Value = "عنوان";
        worksheet.Cell(1, 2).Value = "تعداد";
        worksheet.Cell(2, 1).Value = "تعداد واگن‌های فعال";
        worksheet.Cell(2, 2).Value = DailyActiveCount;
        worksheet.Cell(3, 1).Value = "تعداد واگن‌های متوقف";
        worksheet.Cell(3, 2).Value = DailyStopCount;

        var row = 5;
        row = WriteCountSection(worksheet, row, "تعداد بر اساس دسته وضعیت", DailyStatusSub1Counts);
        row = WriteCountSection(worksheet, row + 1, "تعداد بر اساس زیر دسته وضعیت", DailyStatusSub2Counts);
        WriteCountSection(worksheet, row + 1, "تعداد بر اساس شرح وضعیت", DailyStatusSub3Counts);
        FinishWorksheet(worksheet);
    }

    private static int WriteCountSection(IXLWorksheet worksheet, int startRow, string title, IEnumerable<ReportCountDto> items)
    {
        worksheet.Cell(startRow, 1).Value = title;
        worksheet.Cell(startRow, 1).Style.Font.Bold = true;
        worksheet.Cell(startRow + 1, 1).Value = "عنوان";
        worksheet.Cell(startRow + 1, 2).Value = "تعداد";

        var row = startRow + 2;
        foreach (var item in items)
        {
            worksheet.Cell(row, 1).Value = item.Title;
            worksheet.Cell(row, 2).Value = item.Count;
            row++;
        }

        return row;
    }

    private void ExportWagonHistory(XLWorkbook workbook)
    {
        var worksheet = CreateWorksheet(workbook, "سوابق رویدادهای واگن");
        WriteHeaders(worksheet, "شناسه", "تاریخ رویداد", "شماره واگن", "نوع واگن", "وضعیت", "دسته وضعیت",
            "زیر دسته وضعیت", "شرح وضعیت", "شهر / منطقه", "محل استقرار", "محل دقیق", "کد مسیر",
            "مبدأ", "مقصد", "مسافت کیلومتر", "شرکت پیمانکار / بهره‌بردار", "نقش شرکت", "توضیحات");

        var row = 2;
        foreach (var item in WagonHistoryItems)
        {
            worksheet.Cell(row, 1).Value = item.EventId;
            worksheet.Cell(row, 2).Value = item.EventDatePersian;
            worksheet.Cell(row, 3).Value = item.WagonNumber;
            worksheet.Cell(row, 4).Value = item.WagonType ?? string.Empty;
            worksheet.Cell(row, 5).Value = item.Status;
            worksheet.Cell(row, 6).Value = item.StatusSub1;
            worksheet.Cell(row, 7).Value = item.StatusSub2;
            worksheet.Cell(row, 8).Value = item.StatusSub3;
            worksheet.Cell(row, 9).Value = item.Location1 ?? string.Empty;
            worksheet.Cell(row, 10).Value = item.Location2 ?? string.Empty;
            worksheet.Cell(row, 11).Value = item.Location3 ?? string.Empty;
            worksheet.Cell(row, 12).Value = item.RouteCode?.ToString() ?? string.Empty;
            worksheet.Cell(row, 13).Value = item.FromStation ?? string.Empty;
            worksheet.Cell(row, 14).Value = item.ToStation ?? string.Empty;
            worksheet.Cell(row, 15).Value = item.DistanceKm;
            worksheet.Cell(row, 16).Value = item.CompanyContractor ?? string.Empty;
            worksheet.Cell(row, 17).Value = item.CompanyContractorRole;
            worksheet.Cell(row, 18).Value = item.Description ?? string.Empty;
            row++;
        }

        FinishWorksheet(worksheet);
    }

    private void ExportContractor(XLWorkbook workbook)
    {
        var worksheet = CreateWorksheet(workbook, "گزارش عملکرد پیمانکاران");
        WriteHeaders(worksheet, "شرکت پیمانکار", "نقش شرکت", "تعداد");

        var row = 2;
        foreach (var item in ContractorItems)
        {
            worksheet.Cell(row, 1).Value = item.Contractor;
            worksheet.Cell(row, 2).Value = item.Role;
            worksheet.Cell(row, 3).Value = item.Count;
            row++;
        }

        FinishWorksheet(worksheet);
    }

    private void ExportRouteMovement(XLWorkbook workbook)
    {
        var worksheet = CreateWorksheet(workbook, "گزارش مسیرهای حرکتی");
        WriteHeaders(worksheet, "شناسه", "تاریخ رویداد", "شماره واگن", "کد مسیر", "مبدأ", "مقصد",
            "مسافت کیلومتر", "شرکت پیمانکار / بهره‌بردار");

        var row = 2;
        foreach (var item in RouteMovementItems)
        {
            worksheet.Cell(row, 1).Value = item.EventId;
            worksheet.Cell(row, 2).Value = item.EventDatePersian;
            worksheet.Cell(row, 3).Value = item.WagonNumber;
            worksheet.Cell(row, 4).Value = item.RouteCode;
            worksheet.Cell(row, 5).Value = item.FromStation;
            worksheet.Cell(row, 6).Value = item.ToStation;
            worksheet.Cell(row, 7).Value = item.DistanceKm;
            worksheet.Cell(row, 8).Value = item.CompanyContractor ?? string.Empty;
            row++;
        }

        FinishWorksheet(worksheet);
    }

    private static IXLWorksheet CreateWorksheet(XLWorkbook workbook, string name)
    {
        var worksheet = workbook.Worksheets.Add(name);
        worksheet.RightToLeft = true;
        return worksheet;
    }

    private static void WriteHeaders(IXLWorksheet worksheet, params string[] headers)
    {
        for (var i = 0; i < headers.Length; i++)
            worksheet.Cell(1, i + 1).Value = headers[i];

        worksheet.Row(1).Style.Font.Bold = true;
        worksheet.Row(1).Style.Fill.BackgroundColor = XLColor.LightBlue;
    }

    private static void FinishWorksheet(IXLWorksheet worksheet)
    {
        worksheet.Columns().AdjustToContents();
    }
}
