using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Helpers;
using WagonEvents.Core.Models;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

public partial class RailwayMovementRequestViewModel : ViewModelBase
{
    private readonly IPlanningService _planningService;
    private readonly IMasterDataService _masterDataService;

    [ObservableProperty] private DateTime? requestDate = DateTime.Today;
    [ObservableProperty] private string trainNumber = string.Empty;
    [ObservableProperty] private int? selectedRouteId;
    [ObservableProperty] private int? selectedFromStationId;
    [ObservableProperty] private int? selectedToStationId;
    [ObservableProperty] private int distanceKm;
    [ObservableProperty] private string departureTime = "08:00";
    [ObservableProperty] private string arrivalTime = string.Empty;
    [ObservableProperty] private int arrivalDayOffset;
    [ObservableProperty] private int requiredWagonCount = 1;
    [ObservableProperty] private int? selectedWagonTypeId;
    [ObservableProperty] private string requestType = "عادی";
    [ObservableProperty] private string requestStatus = "دریافت شده";
    [ObservableProperty] private string? description;
    [ObservableProperty] private string message = string.Empty;

    public ObservableCollection<RouteLookupDto> Routes { get; } = new();
    public ObservableCollection<StationLookupDto> Stations { get; } = new();
    public ObservableCollection<LookupItemDto> WagonTypes { get; } = new();
    public ObservableCollection<StatusOptionDto> RequestTypes { get; } = new()
    {
        new() { Value = "عادی", Title = "عادی" },
        new() { Value = "فوق‌العاده", Title = "فوق‌العاده" },
        new() { Value = "اصلاحی", Title = "اصلاحی" },
        new() { Value = "لغو شده", Title = "لغو شده" }
    };
    public ObservableCollection<StatusOptionDto> RequestStatuses { get; } = new()
    {
        new() { Value = "دریافت شده", Title = "دریافت شده" },
        new() { Value = "در حال تخصیص", Title = "در حال تخصیص" },
        new() { Value = "آماده اعلام", Title = "آماده اعلام" },
        new() { Value = "اعلام شده به راه‌آهن", Title = "اعلام شده به راه‌آهن" },
        new() { Value = "اصلاح شده", Title = "اصلاح شده" },
        new() { Value = "لغو شده", Title = "لغو شده" },
        new() { Value = "تبدیل شده به رویداد", Title = "تبدیل شده به رویداد" }
    };
    public ObservableCollection<RailwayMovementRequest> Requests { get; } = new();

    public RailwayMovementRequestViewModel(IPlanningService planningService, IMasterDataService masterDataService)
    {
        _planningService = planningService;
        _masterDataService = masterDataService;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        await FillAsync(Routes, await _masterDataService.GetActiveRoutesAsync());
        await FillAsync(Stations, await _masterDataService.GetActiveStationsAsync());
        await FillAsync(WagonTypes, await _masterDataService.GetActiveWagonTypesAsync());
        await RefreshAsync();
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
    private async Task SaveAsync()
    {
        Message = string.Empty;
        if (!RequestDate.HasValue)
        {
            Message = "تاریخ برنامه الزامی است.";
            return;
        }

        if (!TimeSpan.TryParse(PersianDateHelper.NormalizePersianDigits(DepartureTime), out var departure))
        {
            Message = "ساعت حرکت معتبر نیست.";
            return;
        }

        TimeSpan? arrival = null;
        if (!string.IsNullOrWhiteSpace(ArrivalTime))
        {
            if (!TimeSpan.TryParse(PersianDateHelper.NormalizePersianDigits(ArrivalTime), out var parsedArrival))
            {
                Message = "ساعت ورود معتبر نیست.";
                return;
            }
            arrival = parsedArrival;
        }

        var route = Routes.FirstOrDefault(x => x.Id == SelectedRouteId);
        var from = Stations.FirstOrDefault(x => x.Id == SelectedFromStationId);
        var to = Stations.FirstOrDefault(x => x.Id == SelectedToStationId);
        var wagonType = WagonTypes.FirstOrDefault(x => x.Id == SelectedWagonTypeId);
        if (route is null || from is null || to is null)
        {
            Message = "کد مسیر را از فهرست انتخاب کنید.";
            return;
        }

        await _planningService.SaveRailwayMovementRequestAsync(new RailwayMovementRequest
        {
            RequestDate = RequestDate.Value.Date,
            TrainNumber = TrainNumber,
            RouteId = route.Id,
            RouteCode = route.RouteCode,
            FromStationId = from.Id,
            ToStationId = to.Id,
            FromStationSnapshot = from.Title,
            ToStationSnapshot = to.Title,
            DistanceKm = DistanceKm,
            DepartureTime = departure,
            ArrivalTime = arrival,
            ArrivalDayOffset = ArrivalDayOffset,
            RequiredWagonCount = RequiredWagonCount,
            RequiredWagonTypeId = wagonType?.Id,
            RequiredWagonTypeSnapshot = wagonType?.Title,
            RequestType = RequestType,
            RequestStatus = RequestStatus,
            Description = Description
        });

        Message = "برنامه اعلامی راه‌آهن ذخیره شد. هنوز رویداد واقعی ایجاد نشده است.";
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        Requests.Clear();
        foreach (var item in await _planningService.GetRailwayMovementRequestsAsync())
            Requests.Add(item);
    }

    private static Task FillAsync<T>(ObservableCollection<T> target, IReadOnlyList<T> source)
    {
        target.Clear();
        foreach (var item in source)
            target.Add(item);
        return Task.CompletedTask;
    }
}
