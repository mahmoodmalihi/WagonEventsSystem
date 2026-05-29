using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WagonEvents.Core.DTOs;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

/// <summary>
/// ViewModel ویرایش/ایجاد رویداد واگن
/// </summary>
public partial class WagonEventEditViewModel : ViewModelBase
{
    private readonly IWagonEventService _service;

    [ObservableProperty]
    private int _eventId;

    [ObservableProperty]
    private string _eventDatePersian = string.Empty;

    [ObservableProperty]
    private string _wagonNumber = string.Empty;

    [ObservableProperty]
    private string? _wagonType;

    [ObservableProperty]
    private string _status = "Active";

    [ObservableProperty]
    private string _statusSub1 = string.Empty;

    [ObservableProperty]
    private string _statusSub2 = string.Empty;

    [ObservableProperty]
    private string _statusSub3 = string.Empty;

    [ObservableProperty]
    private string? _location1;

    [ObservableProperty]
    private string? _location2;

    [ObservableProperty]
    private string? _location3;

    [ObservableProperty]
    private int? _routeCode;

    [ObservableProperty]
    private string? _fromStation;

    [ObservableProperty]
    private string? _toStation;

    [ObservableProperty]
    private int _distanceKm;

    [ObservableProperty]
    private string? _companyContractor;

    [ObservableProperty]
    private string _companyContractorRole = string.Empty;

    [ObservableProperty]
    private string? _createdBy;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    private string _validationMessage = string.Empty;

    [ObservableProperty]
    private bool _isEditMode;

    public bool IsStopStatus => Status == "Stop";
    public bool IsActiveStatus => Status == "Active";

    public WagonEventEditViewModel(IWagonEventService service)
    {
        _service = service;
    }

    partial void OnStatusChanged(string value)
    {
        OnPropertyChanged(nameof(IsStopStatus));
        OnPropertyChanged(nameof(IsActiveStatus));

        if (value == "Stop")
        {
            RouteCode = null;
            FromStation = null;
            ToStation = null;
            DistanceKm = 0;
        }
    }

    public void LoadForEdit(WagonEventDto dto)
    {
        IsEditMode = true;
        EventId = dto.EventId;
        EventDatePersian = dto.EventDatePersian;
        WagonNumber = dto.WagonNumber;
        WagonType = dto.WagonType;
        Status = dto.Status;
        StatusSub1 = dto.StatusSub1;
        StatusSub2 = dto.StatusSub2;
        StatusSub3 = dto.StatusSub3;
        Location1 = dto.Location1;
        Location2 = dto.Location2;
        Location3 = dto.Location3;
        RouteCode = dto.RouteCode;
        FromStation = dto.FromStation;
        ToStation = dto.ToStation;
        DistanceKm = dto.DistanceKm;
        CompanyContractor = dto.CompanyContractor;
        CompanyContractorRole = dto.CompanyContractorRole;
        CreatedBy = dto.CreatedBy;
        Description = dto.Description;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ValidationMessage = string.Empty;
        IsBusy = true;
        BusyMessage = "در حال ذخیره...";
        try
        {
            var dto = new WagonEventDto
            {
                EventId = EventId,
                EventDatePersian = EventDatePersian,
                WagonNumber = WagonNumber,
                WagonType = WagonType,
                Status = Status,
                StatusSub1 = StatusSub1,
                StatusSub2 = StatusSub2,
                StatusSub3 = StatusSub3,
                Location1 = Location1,
                Location2 = Location2,
                Location3 = Location3,
                RouteCode = RouteCode,
                FromStation = FromStation,
                ToStation = ToStation,
                DistanceKm = DistanceKm,
                CompanyContractor = CompanyContractor,
                CompanyContractorRole = CompanyContractorRole,
                CreatedBy = CreatedBy,
                Description = Description
            };

            var result = IsEditMode
                ? await _service.UpdateAsync(dto)
                : await _service.CreateAsync(dto);

            if (!result.IsSuccess)
                ValidationMessage = result.ErrorMessage ?? "خطا در ذخیره.";
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    [RelayCommand]
    private void Reset()
    {
        EventId = 0;
        EventDatePersian = string.Empty;
        WagonNumber = string.Empty;
        WagonType = null;
        Status = "Active";
        StatusSub1 = string.Empty;
        StatusSub2 = string.Empty;
        StatusSub3 = string.Empty;
        Location1 = null;
        Location2 = null;
        Location3 = null;
        RouteCode = null;
        FromStation = null;
        ToStation = null;
        DistanceKm = 0;
        CompanyContractor = null;
        CompanyContractorRole = string.Empty;
        CreatedBy = null;
        Description = null;
        ValidationMessage = string.Empty;
        IsEditMode = false;
    }
}