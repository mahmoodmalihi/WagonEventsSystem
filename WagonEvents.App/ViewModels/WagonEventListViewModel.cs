using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WagonEvents.Core.DTOs;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

/// <summary>
/// ViewModel لیست رویدادهای واگن
/// </summary>
public partial class WagonEventListViewModel : ViewModelBase
{
    private readonly IWagonEventService _service;

    [ObservableProperty]
    private ObservableCollection<WagonEventDto> _wagonEvents = new();

    [ObservableProperty]
    private WagonEventDto? _selectedEvent;

    [ObservableProperty]
    private string _searchWagonNumber = string.Empty;

    [ObservableProperty]
    private string _searchWagonType = string.Empty;

    [ObservableProperty]
    private string _filterFromDate = string.Empty;

    [ObservableProperty]
    private string _filterToDate = string.Empty;

    [ObservableProperty]
    private string _filterStatus = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public WagonEventListViewModel(IWagonEventService service)
    {
        _service = service;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        BusyMessage = "در حال بارگذاری...";
        try
        {
            var result = await _service.GetAllAsync();
            if (result.IsSuccess && result.Data is not null)
            {
                WagonEvents = new ObservableCollection<WagonEventDto>(result.Data);
                StatusMessage = $"{WagonEvents.Count} رویداد بارگذاری شد.";
            }
            else
            {
                StatusMessage = result.ErrorMessage ?? "خطا در بارگذاری داده‌ها.";
            }
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        IsBusy = true;
        BusyMessage = "در حال جستجو...";
        try
        {
            var filter = new WagonEventFilterDto
            {
                WagonNumber = SearchWagonNumber,
                WagonType = SearchWagonType,
                FromDatePersian = FilterFromDate,
                ToDatePersian = FilterToDate,
                Status = FilterStatus
            };
            var result = await _service.GetFilteredAsync(filter);
            if (result.IsSuccess && result.Data is not null)
            {
                WagonEvents = new ObservableCollection<WagonEventDto>(result.Data);
                StatusMessage = $"{WagonEvents.Count} رویداد یافت شد.";
            }
            else
            {
                StatusMessage = result.ErrorMessage ?? "خطا در جستجو.";
            }
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(int eventId)
    {
        var result = await _service.DeleteAsync(eventId);
        if (result.IsSuccess)
        {
            await LoadAsync();
            StatusMessage = "رویداد با موفقیت حذف شد.";
        }
        else
        {
            StatusMessage = result.ErrorMessage ?? "خطا در حذف رویداد.";
        }
    }
}