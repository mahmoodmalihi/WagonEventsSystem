using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Helpers;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

public partial class EventFormViewModel : ViewModelBase
{
    private readonly IWagonEventService _eventService;
    private readonly IMasterDataService _masterDataService;
    private readonly SemaphoreSlim _lookupSemaphore = new(1, 1);
    private bool _lookupsLoaded;
    private bool _isInitializing;

    [ObservableProperty]
    private DateTime? eventDate;

    [ObservableProperty]
    private string eventDatePersian = string.Empty;

    [ObservableProperty]
    private string status = "Active";

    [ObservableProperty]
    private string? location1;

    [ObservableProperty]
    private string? location2;

    [ObservableProperty]
    private string? description;

    [ObservableProperty]
    private string validationMessage = string.Empty;

    [ObservableProperty]
    private bool isEditMode;

    [ObservableProperty]
    private int eventId;

    [ObservableProperty]
    private int distanceKm;

    [ObservableProperty]
    private int? selectedWagonId;

    [ObservableProperty]
    private int? selectedWagonTypeId;

    [ObservableProperty]
    private int? selectedStatusLevel1Id;

    [ObservableProperty]
    private int? selectedStatusLevel2Id;

    [ObservableProperty]
    private int? selectedStatusLevel3Id;

    [ObservableProperty]
    private int? selectedExactLocationId;

    [ObservableProperty]
    private int? selectedRouteId;

    [ObservableProperty]
    private int? selectedFromStationId;

    [ObservableProperty]
    private int? selectedToStationId;

    [ObservableProperty]
    private int? selectedContractorId;

    [ObservableProperty]
    private int? selectedCompanyRoleId;

    public ObservableCollection<StatusOptionDto> StatusOptions { get; } = new()
    {
        new() { Value = "Active", Title = "فعال" },
        new() { Value = "Stop", Title = "متوقف" }
    };
    public ObservableCollection<WagonLookupDto> Wagons { get; } = new();
    public ObservableCollection<LookupItemDto> WagonTypes { get; } = new();
    public ObservableCollection<StatusLevel1LookupDto> StatusLevel1Items { get; } = new();
    public ObservableCollection<StatusLevel2LookupDto> StatusLevel2Items { get; } = new();
    public ObservableCollection<StatusLevel3LookupDto> StatusLevel3Items { get; } = new();
    public ObservableCollection<StationLookupDto> Stations { get; } = new();
    public ObservableCollection<RouteLookupDto> Routes { get; } = new();
    public ObservableCollection<LookupItemDto> Contractors { get; } = new();
    public ObservableCollection<LookupItemDto> CompanyRoles { get; } = new();
    public ObservableCollection<LookupItemDto> ExactLocations { get; } = new();

    public bool IsStopStatus => Status == "Stop";
    public bool RouteFieldsEnabled => !IsStopStatus;

    public EventFormViewModel(IWagonEventService eventService, IMasterDataService masterDataService)
    {
        _eventService = eventService;
        _masterDataService = masterDataService;
    }

    partial void OnEventDateChanged(DateTime? value)
    {
        EventDatePersian = value.HasValue ? PersianDateHelper.ToPersianDate(value.Value) : string.Empty;
    }

    partial void OnStatusChanged(string value)
    {
        if (_isInitializing)
            return;

        OnPropertyChanged(nameof(IsStopStatus));
        OnPropertyChanged(nameof(RouteFieldsEnabled));
        SelectedStatusLevel1Id = null;
        SelectedStatusLevel2Id = null;
        SelectedStatusLevel3Id = null;
        StatusLevel1Items.Clear();
        StatusLevel2Items.Clear();
        StatusLevel3Items.Clear();

        if (value == "Stop")
            ClearRoute();

        _ = LoadStatusLevel1Async();
    }

    partial void OnSelectedWagonIdChanged(int? value)
    {
        if (_isInitializing)
            return;

        var wagon = Wagons.FirstOrDefault(x => x.Id == value);
        if (wagon?.WagonTypeId is not null)
            SelectedWagonTypeId = wagon.WagonTypeId;
    }

    partial void OnSelectedStatusLevel1IdChanged(int? value)
    {
        if (_isInitializing)
            return;

        SelectedStatusLevel2Id = null;
        SelectedStatusLevel3Id = null;
        StatusLevel2Items.Clear();
        StatusLevel3Items.Clear();
        _ = LoadStatusLevel2Async();
    }

    partial void OnSelectedStatusLevel2IdChanged(int? value)
    {
        if (_isInitializing)
            return;

        SelectedStatusLevel3Id = null;
        StatusLevel3Items.Clear();
        _ = LoadStatusLevel3Async();
    }

    partial void OnSelectedRouteIdChanged(int? value)
    {
        var route = Routes.FirstOrDefault(x => x.Id == value);
        if (route is null)
            return;

        SelectedFromStationId = route.FromStationId;
        SelectedToStationId = route.ToStationId;
        DistanceKm = route.DistanceKm;
    }

    [RelayCommand]
    public async Task LoadLookupsAsync()
    {
        if (_lookupsLoaded)
            return;

        await _lookupSemaphore.WaitAsync();
        try
        {
            if (_lookupsLoaded)
                return;

            await FillAsync(WagonTypes, await _masterDataService.GetActiveWagonTypesAsync());
            await FillAsync(Wagons, await _masterDataService.GetActiveWagonsAsync());
            await FillAsync(Stations, await _masterDataService.GetActiveStationsAsync());
            await FillAsync(Routes, await _masterDataService.GetActiveRoutesAsync());
            await FillAsync(Contractors, await _masterDataService.GetActiveContractorsAsync());
            await FillAsync(CompanyRoles, await _masterDataService.GetActiveCompanyRolesAsync());
            await FillAsync(ExactLocations, await _masterDataService.GetActiveExactLocationsAsync());
            await LoadStatusLevel1Async();
            _lookupsLoaded = true;
        }
        catch (Exception ex)
        {
            ValidationMessage = GetFriendlyErrorMessage(ex);
        }
        finally
        {
            _lookupSemaphore.Release();
        }
    }

    private async Task LoadStatusLevel1Async()
    {
        StatusLevel1Items.Clear();
        foreach (var item in await _masterDataService.GetStatusLevel1Async(Status))
            StatusLevel1Items.Add(item);
    }

    private async Task LoadStatusLevel2Async()
    {
        if (!SelectedStatusLevel1Id.HasValue)
            return;

        foreach (var item in await _masterDataService.GetStatusLevel2Async(SelectedStatusLevel1Id.Value))
            StatusLevel2Items.Add(item);
    }

    private async Task LoadStatusLevel3Async()
    {
        if (!SelectedStatusLevel2Id.HasValue)
            return;

        foreach (var item in await _masterDataService.GetStatusLevel3Async(SelectedStatusLevel2Id.Value))
            StatusLevel3Items.Add(item);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ValidationMessage = string.Empty;
        if (!ValidateFields())
            return;

        var wagon = Wagons.First(x => x.Id == SelectedWagonId);
        var wagonType = WagonTypes.FirstOrDefault(x => x.Id == SelectedWagonTypeId);
        var level1 = StatusLevel1Items.First(x => x.Id == SelectedStatusLevel1Id);
        var level2 = StatusLevel2Items.First(x => x.Id == SelectedStatusLevel2Id);
        var level3 = StatusLevel3Items.First(x => x.Id == SelectedStatusLevel3Id);
        var route = Routes.FirstOrDefault(x => x.Id == SelectedRouteId);
        var fromStation = Stations.FirstOrDefault(x => x.Id == SelectedFromStationId);
        var toStation = Stations.FirstOrDefault(x => x.Id == SelectedToStationId);
        var contractor = Contractors.FirstOrDefault(x => x.Id == SelectedContractorId);
        var role = CompanyRoles.First(x => x.Id == SelectedCompanyRoleId);
        var exactLocation = ExactLocations.FirstOrDefault(x => x.Id == SelectedExactLocationId);

        IsBusy = true;
        BusyMessage = "در حال ذخیره...";
        try
        {
            var dto = new WagonEventDto
            {
                EventId = EventId,
                EventDatePersian = PersianDateHelper.ToPersianDate(EventDate!.Value),
                WagonId = wagon.Id,
                WagonTypeId = wagonType?.Id,
                StatusLevel1Id = level1.Id,
                StatusLevel2Id = level2.Id,
                StatusLevel3Id = level3.Id,
                ExactLocationId = exactLocation?.Id,
                RouteId = route?.Id,
                FromStationId = fromStation?.Id,
                ToStationId = toStation?.Id,
                ContractorId = contractor?.Id,
                CompanyRoleId = role.Id,
                WagonNumber = wagon.WagonNumber,
                WagonType = wagonType?.Title,
                Status = Status,
                StatusSub1 = level1.Title,
                StatusSub2 = level2.Title,
                StatusSub3 = level3.Title,
                Location1 = Location1,
                Location2 = Location2,
                Location3 = exactLocation?.Title,
                RouteCode = route?.RouteCode,
                FromStation = fromStation?.Title,
                ToStation = toStation?.Title,
                DistanceKm = DistanceKm,
                CompanyContractor = contractor?.Title,
                CompanyContractorRole = role.Title,
                Description = Description
            };

            var result = IsEditMode
                ? await _eventService.UpdateAsync(dto)
                : await _eventService.CreateAsync(dto);

            ValidationMessage = result.IsSuccess ? "رکورد با موفقیت ذخیره شد." : result.ErrorMessage ?? "خطا در ذخیره.";
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    [RelayCommand]
    private void Cancel() => Reset();

    [RelayCommand]
    private void ClearForm() => Reset();

    private bool ValidateFields()
    {
        if (!EventDate.HasValue)
            return Fail("تاریخ رویداد الزامی است.");
        if (!SelectedWagonId.HasValue)
            return Fail("شماره واگن را از فهرست انتخاب کنید.");
        if (!SelectedWagonTypeId.HasValue)
            return Fail("نوع واگن را از فهرست انتخاب کنید.");
        if (string.IsNullOrWhiteSpace(Status))
            return Fail("وضعیت اصلی الزامی است.");
        if (!SelectedStatusLevel1Id.HasValue)
            return Fail("دسته وضعیت را از فهرست انتخاب کنید.");
        if (!SelectedStatusLevel2Id.HasValue)
            return Fail("زیر دسته وضعیت را از فهرست انتخاب کنید.");
        if (!SelectedStatusLevel3Id.HasValue)
            return Fail("شرح وضعیت را از فهرست انتخاب کنید.");
        if (!SelectedCompanyRoleId.HasValue)
            return Fail("نقش شرکت را از فهرست انتخاب کنید.");
        if (!SelectedContractorId.HasValue)
            return Fail("شرکت پیمانکار را از فهرست انتخاب کنید.");
        if (!SelectedExactLocationId.HasValue)
            return Fail("محل دقیق را از فهرست انتخاب کنید.");

        var isRental = IsRentalSelection();
        if (Status == "Stop")
        {
            if (SelectedRouteId.HasValue || SelectedFromStationId.HasValue || SelectedToStationId.HasValue || DistanceKm != 0)
                return Fail("برای وضعیت توقف، اطلاعات مسیر نباید تکمیل شود.");
        }
        else if (Status == "Active" || isRental)
        {
            if (!SelectedRouteId.HasValue || !SelectedFromStationId.HasValue || !SelectedToStationId.HasValue || DistanceKm <= 0)
                return Fail(!SelectedRouteId.HasValue ? "کد مسیر را از فهرست انتخاب کنید." : "برای وضعیت فعال یا اجاره، تکمیل اطلاعات مسیر الزامی است.");
        }

        return true;
    }

    private bool IsRentalSelection()
    {
        var titles = new[]
        {
            StatusLevel1Items.FirstOrDefault(x => x.Id == SelectedStatusLevel1Id)?.Title,
            StatusLevel2Items.FirstOrDefault(x => x.Id == SelectedStatusLevel2Id)?.Title,
            StatusLevel3Items.FirstOrDefault(x => x.Id == SelectedStatusLevel3Id)?.Title
        };

        return titles.Any(x => x == "اجاره");
    }

    private bool Fail(string message)
    {
        ValidationMessage = message;
        return false;
    }

    public void LoadForEdit(WagonEventDto dto)
    {
        _ = LoadForEditAsync(dto);
    }

    public async Task LoadForEditAsync(WagonEventDto dto)
    {
        await _lookupSemaphore.WaitAsync();
        try
        {
            _isInitializing = true;
            if (!_lookupsLoaded)
            {
                await FillAsync(WagonTypes, await _masterDataService.GetActiveWagonTypesAsync());
                await FillAsync(Wagons, await _masterDataService.GetActiveWagonsAsync());
                await FillAsync(Stations, await _masterDataService.GetActiveStationsAsync());
                await FillAsync(Routes, await _masterDataService.GetActiveRoutesAsync());
                await FillAsync(Contractors, await _masterDataService.GetActiveContractorsAsync());
                await FillAsync(CompanyRoles, await _masterDataService.GetActiveCompanyRolesAsync());
                await FillAsync(ExactLocations, await _masterDataService.GetActiveExactLocationsAsync());
                _lookupsLoaded = true;
            }

            IsEditMode = true;
            EventId = dto.EventId;
            EventDate = PersianDateHelper.FromPersianDate(dto.EventDatePersian);
            Status = dto.Status;
            OnPropertyChanged(nameof(IsStopStatus));
            OnPropertyChanged(nameof(RouteFieldsEnabled));
            await LoadStatusLevel1Async();
            SelectedWagonId = dto.WagonId ?? Wagons.FirstOrDefault(x => x.WagonNumber == dto.WagonNumber)?.Id;
            SelectedWagonTypeId = dto.WagonTypeId ?? WagonTypes.FirstOrDefault(x => x.Title == dto.WagonType)?.Id;
            SelectedStatusLevel1Id = dto.StatusLevel1Id ?? StatusLevel1Items.FirstOrDefault(x => x.Title == dto.StatusSub1)?.Id;
            await LoadStatusLevel2Async();
            SelectedStatusLevel2Id = dto.StatusLevel2Id ?? StatusLevel2Items.FirstOrDefault(x => x.Title == dto.StatusSub2)?.Id;
            await LoadStatusLevel3Async();
            SelectedStatusLevel3Id = dto.StatusLevel3Id ?? StatusLevel3Items.FirstOrDefault(x => x.Title == dto.StatusSub3)?.Id;
            SelectedExactLocationId = dto.ExactLocationId ?? ExactLocations.FirstOrDefault(x => x.Title == dto.Location3)?.Id;
            SelectedRouteId = dto.RouteId ?? Routes.FirstOrDefault(x => x.RouteCode == dto.RouteCode)?.Id;
            SelectedFromStationId = dto.FromStationId ?? Stations.FirstOrDefault(x => x.Title == dto.FromStation)?.Id;
            SelectedToStationId = dto.ToStationId ?? Stations.FirstOrDefault(x => x.Title == dto.ToStation)?.Id;
            SelectedContractorId = dto.ContractorId ?? Contractors.FirstOrDefault(x => x.Title == dto.CompanyContractor)?.Id;
            SelectedCompanyRoleId = dto.CompanyRoleId ?? CompanyRoles.FirstOrDefault(x => x.Title == dto.CompanyContractorRole)?.Id;
            Location1 = dto.Location1;
            Location2 = dto.Location2;
            DistanceKm = dto.DistanceKm;
            Description = dto.Description;
            ValidationMessage = string.Empty;
        }
        catch (Exception ex)
        {
            ValidationMessage = GetFriendlyErrorMessage(ex);
        }
        finally
        {
            _isInitializing = false;
            _lookupSemaphore.Release();
        }
    }

    private void Reset()
    {
        EventId = 0;
        EventDate = null;
        Status = "Active";
        SelectedWagonId = null;
        SelectedWagonTypeId = null;
        SelectedStatusLevel1Id = null;
        SelectedStatusLevel2Id = null;
        SelectedStatusLevel3Id = null;
        SelectedExactLocationId = null;
        ClearRoute();
        SelectedContractorId = null;
        SelectedCompanyRoleId = null;
        Location1 = null;
        Location2 = null;
        Description = null;
        ValidationMessage = string.Empty;
        IsEditMode = false;
    }

    private void ClearRoute()
    {
        SelectedRouteId = null;
        SelectedFromStationId = null;
        SelectedToStationId = null;
        DistanceKm = 0;
    }

    private static Task FillAsync<T>(ObservableCollection<T> target, IReadOnlyList<T> source)
    {
        target.Clear();
        foreach (var item in source)
            target.Add(item);

        return Task.CompletedTask;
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

        return $"خطا در بارگذاری فرم رویداد: {message}";
    }
}
