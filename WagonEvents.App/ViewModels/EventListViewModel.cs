using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using WagonEvents.App.Services;
using WagonEvents.App.Views;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Helpers;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

/// <summary>
/// ViewModel لیست رویدادها با فیلتر سمت سرور و صفحه‌بندی
/// </summary>
public partial class EventListViewModel : ViewModelBase
{
    private readonly IWagonEventService _eventService;
    private readonly IExcelExportService _excelExportService;
    private readonly IMasterDataService _masterDataService;

    [ObservableProperty]
    private ObservableCollection<WagonEventDto> events = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
    private WagonEventDto? selectedEvent;

    [ObservableProperty]
    private DateTime? fromDate;

    [ObservableProperty]
    private DateTime? toDate;

    [ObservableProperty]
    private string wagonNumber = string.Empty;

    [ObservableProperty]
    private string wagonType = string.Empty;

    [ObservableProperty]
    private string status = string.Empty;

    [ObservableProperty]
    private string statusSub1 = string.Empty;

    [ObservableProperty]
    private string statusSub2 = string.Empty;

    [ObservableProperty]
    private string statusSub3 = string.Empty;

    [ObservableProperty]
    private string companyContractor = string.Empty;

    [ObservableProperty]
    private string companyContractorRole = string.Empty;

    [ObservableProperty]
    private string routeCode = string.Empty;

    [ObservableProperty]
    private string fromStation = string.Empty;

    [ObservableProperty]
    private string toStation = string.Empty;

    [ObservableProperty]
    private string location3 = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageInfo))]
    [NotifyPropertyChangedFor(nameof(CanGoPrevious))]
    [NotifyPropertyChangedFor(nameof(CanGoNext))]
    private int pageNumber = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageInfo))]
    private int pageSize = 50;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageInfo))]
    [NotifyPropertyChangedFor(nameof(CanGoNext))]
    private int totalCount;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageInfo))]
    [NotifyPropertyChangedFor(nameof(CanGoNext))]
    private int totalPages;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public string PageInfo => TotalPages == 0
        ? "صفحه 0 از 0"
        : $"صفحه {PageNumber} از {TotalPages} - تعداد کل: {TotalCount}";

    public bool CanGoPrevious => PageNumber > 1;

    public bool CanGoNext => PageNumber < TotalPages;

    public ObservableCollection<StatusOptionDto> StatusOptions { get; } = new()
    {
        new() { Value = string.Empty, Title = "همه" },
        new() { Value = "Active", Title = "فعال" },
        new() { Value = "Stop", Title = "متوقف" }
    };

    public ObservableCollection<WagonLookupDto> Wagons { get; } = new();
    public ObservableCollection<LookupItemDto> WagonTypes { get; } = new();
    public ObservableCollection<StatusLevel1LookupDto> StatusLevel1Items { get; } = new();
    public ObservableCollection<StatusLevel2LookupDto> StatusLevel2Items { get; } = new();
    public ObservableCollection<StatusLevel3LookupDto> StatusLevel3Items { get; } = new();
    public ObservableCollection<RouteLookupDto> Routes { get; } = new();
    public ObservableCollection<StationLookupDto> Stations { get; } = new();
    public ObservableCollection<LookupItemDto> Contractors { get; } = new();
    public ObservableCollection<LookupItemDto> CompanyRoles { get; } = new();
    public ObservableCollection<LookupItemDto> ExactLocations { get; } = new();

    public EventListViewModel(IWagonEventService eventService, IExcelExportService excelExportService, IMasterDataService masterDataService)
    {
        _eventService = eventService;
        _excelExportService = excelExportService;
        _masterDataService = masterDataService;
    }

    partial void OnStatusChanged(string value)
    {
        StatusSub1 = string.Empty;
        StatusSub2 = string.Empty;
        StatusSub3 = string.Empty;
        StatusLevel1Items.Clear();
        StatusLevel2Items.Clear();
        StatusLevel3Items.Clear();
        _ = LoadStatusLevel1Async();
    }

    partial void OnStatusSub1Changed(string value)
    {
        StatusSub2 = string.Empty;
        StatusSub3 = string.Empty;
        StatusLevel2Items.Clear();
        StatusLevel3Items.Clear();
        _ = LoadStatusLevel2Async();
    }

    partial void OnStatusSub2Changed(string value)
    {
        StatusSub3 = string.Empty;
        StatusLevel3Items.Clear();
        _ = LoadStatusLevel3Async();
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        try
        {
            await LoadLookupsAsync();
            await LoadPageAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = GetFriendlyErrorMessage(ex);
        }
    }

    private async Task LoadLookupsAsync()
    {
        try
        {
            Fill(WagonTypes, await _masterDataService.GetActiveWagonTypesAsync());
            Fill(Wagons, await _masterDataService.GetActiveWagonsAsync());
            Fill(Routes, await _masterDataService.GetActiveRoutesAsync());
            Fill(Stations, await _masterDataService.GetActiveStationsAsync());
            Fill(Contractors, await _masterDataService.GetActiveContractorsAsync());
            Fill(CompanyRoles, await _masterDataService.GetActiveCompanyRolesAsync());
            Fill(ExactLocations, await _masterDataService.GetActiveExactLocationsAsync());
            await LoadStatusLevel1Async();
        }
        catch (Exception ex)
        {
            StatusMessage = GetFriendlyErrorMessage(ex);
        }
    }

    private async Task LoadStatusLevel1Async()
    {
        if (string.IsNullOrWhiteSpace(Status))
            return;

        Fill(StatusLevel1Items, await _masterDataService.GetStatusLevel1Async(Status));
    }

    private async Task LoadStatusLevel2Async()
    {
        var level1 = StatusLevel1Items.FirstOrDefault(x => x.Title == StatusSub1);
        if (level1 is null)
            return;

        Fill(StatusLevel2Items, await _masterDataService.GetStatusLevel2Async(level1.Id));
    }

    private async Task LoadStatusLevel3Async()
    {
        var level2 = StatusLevel2Items.FirstOrDefault(x => x.Title == StatusSub2);
        if (level2 is null)
            return;

        Fill(StatusLevel3Items, await _masterDataService.GetStatusLevel3Async(level2.Id));
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        PageNumber = 1;
        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task ClearFiltersAsync()
    {
        FromDate = null;
        ToDate = null;
        WagonNumber = string.Empty;
        WagonType = string.Empty;
        Status = string.Empty;
        StatusSub1 = string.Empty;
        StatusSub2 = string.Empty;
        StatusSub3 = string.Empty;
        CompanyContractor = string.Empty;
        CompanyContractorRole = string.Empty;
        RouteCode = string.Empty;
        FromStation = string.Empty;
        ToStation = string.Empty;
        Location3 = string.Empty;
        PageNumber = 1;

        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task FirstPageAsync()
    {
        if (!CanGoPrevious)
            return;

        PageNumber = 1;
        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task PreviousPageAsync()
    {
        if (!CanGoPrevious)
            return;

        PageNumber--;
        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task NextPageAsync()
    {
        if (!CanGoNext)
            return;

        PageNumber++;
        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task LastPageAsync()
    {
        if (!CanGoNext)
            return;

        PageNumber = TotalPages;
        await LoadPageAsync();
    }

    [RelayCommand]
    private async Task NewEventAsync()
    {
        await ShowEventFormAsync(null);
        await LoadPageAsync();
    }

    [RelayCommand(CanExecute = nameof(HasSelectedEvent))]
    private async Task EditAsync()
    {
        await ShowEventFormAsync(SelectedEvent);
        await LoadPageAsync();
    }

    [RelayCommand(CanExecute = nameof(HasSelectedEvent))]
    private async Task DeleteAsync()
    {
        if (SelectedEvent is null)
            return;

        var confirm = MessageBox.Show(
            "آیا از حذف این رویداد مطمئن هستید؟",
            "حذف رویداد",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No,
            MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);

        if (confirm != MessageBoxResult.Yes)
            return;

        IsBusy = true;
        BusyMessage = "در حال حذف...";
        try
        {
            var result = await _eventService.DeleteAsync(SelectedEvent.EventId);
            StatusMessage = result.IsSuccess
                ? "رویداد حذف شد."
                : result.ErrorMessage ?? "خطا در حذف رویداد.";

            if (result.IsSuccess)
                await LoadPageAsync();
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    [RelayCommand]
    private void ExportExcel()
    {
        if (Events.Count == 0)
        {
            StatusMessage = "داده‌ای برای خروجی اکسل وجود ندارد.";
            return;
        }

        var dialog = new SaveFileDialog
        {
            Title = "ذخیره خروجی اکسل",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"رویدادهای واگن - صفحه {PageNumber}.xlsx"
        };

        if (dialog.ShowDialog() != true)
            return;

        _excelExportService.ExportWagonEvents(Events, dialog.FileName);
        StatusMessage = "خروجی اکسل ذخیره شد.";
    }

    private async Task LoadPageAsync()
    {
        StatusMessage = string.Empty;

        IsBusy = true;
        BusyMessage = "در حال بارگذاری...";
        try
        {
            if (!ValidateFilters(out var filter))
                return;

            var result = await _eventService.GetPagedAsync(filter);
            if (result.IsSuccess && result.Data is not null)
            {
                Events = new ObservableCollection<WagonEventDto>(result.Data.Items);
                SelectedEvent = null;
                TotalCount = result.Data.TotalCount;
                TotalPages = result.Data.TotalPages;
                PageNumber = result.Data.TotalPages == 0 ? 1 : Math.Min(result.Data.PageNumber, result.Data.TotalPages);
                StatusMessage = $"{Events.Count} رویداد در این صفحه نمایش داده شد.";
            }
            else
            {
                Events.Clear();
                TotalCount = 0;
                TotalPages = 0;
                StatusMessage = result.ErrorMessage ?? "خطا در بارگذاری رویدادها.";
            }
        }
        catch (Exception ex)
        {
            Events.Clear();
            TotalCount = 0;
            TotalPages = 0;
            StatusMessage = GetFriendlyErrorMessage(ex);
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    private bool ValidateFilters(out WagonEventFilterDto filter)
    {
        filter = new WagonEventFilterDto();

        if (FromDate.HasValue && ToDate.HasValue && ToDate.Value.Date < FromDate.Value.Date)
        {
            StatusMessage = "تاریخ پایان نمی‌تواند قبل از تاریخ شروع باشد.";
            return false;
        }

        int? routeCodeValue = null;
        if (!string.IsNullOrWhiteSpace(RouteCode))
        {
            var normalizedRouteCode = PersianDateHelper.NormalizePersianDigits(RouteCode.Trim());
            if (!int.TryParse(normalizedRouteCode, out var parsedRouteCode))
            {
                StatusMessage = "کد مسیر باید عددی باشد.";
                return false;
            }

            routeCodeValue = parsedRouteCode;
        }

        filter = new WagonEventFilterDto
        {
            FromDatePersian = FromDate.HasValue ? PersianDateHelper.ToPersianDate(FromDate.Value) : null,
            ToDatePersian = ToDate.HasValue ? PersianDateHelper.ToPersianDate(ToDate.Value) : null,
            WagonNumber = WagonNumber,
            WagonType = WagonType,
            Status = Status,
            StatusSub1 = StatusSub1,
            StatusSub2 = StatusSub2,
            StatusSub3 = StatusSub3,
            CompanyContractor = CompanyContractor,
            CompanyContractorRole = CompanyContractorRole,
            RouteCode = routeCodeValue,
            FromStation = FromStation,
            ToStation = ToStation,
            Location3 = Location3,
            PageNumber = PageNumber,
            PageSize = PageSize <= 0 ? 50 : PageSize
        };

        return true;
    }

    private bool HasSelectedEvent() => SelectedEvent is not null;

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

        return $"خطا در بارگذاری لیست رویدادها: {message}";
    }

    private async Task ShowEventFormAsync(WagonEventDto? dto)
    {
        try
        {
            var viewModel = App.ServiceProvider.GetRequiredService<EventFormViewModel>();
            if (dto is not null)
                await viewModel.LoadForEditAsync(dto);

            var view = new EventFormView
            {
                DataContext = viewModel
            };

            var window = new Window
            {
                Title = dto is null ? "ثبت رویداد جدید" : "ویرایش رویداد",
                Content = view,
                Width = 900,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                FlowDirection = FlowDirection.RightToLeft,
                Language = System.Windows.Markup.XmlLanguage.GetLanguage("fa-IR"),
                FontFamily = new System.Windows.Media.FontFamily("Tahoma")
            };

            window.ShowDialog();
        }
        catch (Exception ex)
        {
            StatusMessage = GetFriendlyErrorMessage(ex);
        }
    }
}
