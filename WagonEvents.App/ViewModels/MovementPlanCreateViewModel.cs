using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Helpers;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

public partial class MovementPlanCreateViewModel : ViewModelBase
{
    private readonly IMovementDateGenerationService _dateGenerationService;

    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string programType = "SingleDate";
    [ObservableProperty] private DateTime? singleDate = DateTime.Today;
    [ObservableProperty] private DateTime? startDate = DateTime.Today;
    [ObservableProperty] private DateTime? endDate = DateTime.Today;
    [ObservableProperty] private int intervalDays = 1;
    [ObservableProperty] private string selectedWeekDays = "Saturday,Sunday,Monday,Tuesday,Wednesday";
    [ObservableProperty] private string trainNumber = string.Empty;
    [ObservableProperty] private string message = string.Empty;

    public ObservableCollection<StatusOptionDto> ProgramTypes { get; } = new()
    {
        new() { Value = "SingleDate", Title = "تک‌تاریخ" },
        new() { Value = "DateRange", Title = "بازه تاریخی" },
        new() { Value = "DailyRecurrence", Title = "تکرار روزانه" },
        new() { Value = "EveryNDays", Title = "هر چند روز یک‌بار" },
        new() { Value = "SpecificWeekDays", Title = "روزهای خاص هفته" },
        new() { Value = "SelectedDates", Title = "تاریخ‌های خاص" },
        new() { Value = "RoundTrip", Title = "رفت و برگشت" },
        new() { Value = "Extra", Title = "فوق‌العاده" }
    };

    public ObservableCollection<MovementPlanPreviewDto> PreviewRows { get; } = new();

    public MovementPlanCreateViewModel(IMovementDateGenerationService dateGenerationService)
    {
        _dateGenerationService = dateGenerationService;
    }

    [RelayCommand]
    private void Preview()
    {
        PreviewRows.Clear();
        var dates = _dateGenerationService.GenerateDates(new MovementDateGenerationRequestDto
        {
            ProgramType = ProgramType,
            SingleDate = SingleDate,
            StartDate = StartDate,
            EndDate = EndDate,
            IntervalDays = IntervalDays,
            SelectedWeekDays = SelectedWeekDays,
            SelectedDates = SingleDate.HasValue ? new[] { SingleDate.Value } : Array.Empty<DateTime>()
        });

        foreach (var date in dates)
        {
            PreviewRows.Add(new MovementPlanPreviewDto
            {
                PlanDate = date,
                PlanDatePersian = PersianDateHelper.ToPersianDate(date),
                PersianWeekDay = GetPersianWeekDay(date.DayOfWeek),
                TrainNumber = TrainNumber,
                CheckStatus = string.IsNullOrWhiteSpace(TrainNumber) ? "دارای مغایرت" : "معتبر",
                ConflictMessage = string.IsNullOrWhiteSpace(TrainNumber) ? "شماره قطار تکمیل نشده است." : string.Empty
            });
        }

        Message = PreviewRows.Count == 0
            ? "برای این تنظیمات تاریخی تولید نشد."
            : "پیش‌نمایش تولید شد. ذخیره برنامه پیشنهادی در این مرحله رویداد واقعی ایجاد نمی‌کند.";
    }

    [RelayCommand]
    private void SaveValidRows()
    {
        Message = "ردیف‌های معتبر آماده ذخیره هستند. تکمیل مسیر و واگن در نسخه عملیاتی این ویزارد انجام می‌شود و سپس به عنوان برنامه پیشنهادی ذخیره خواهد شد.";
    }

    [RelayCommand]
    private void RemoveConflicts()
    {
        for (var i = PreviewRows.Count - 1; i >= 0; i--)
        {
            if (PreviewRows[i].CheckStatus != "معتبر")
                PreviewRows.RemoveAt(i);
        }
    }

    private static string GetPersianWeekDay(DayOfWeek day) => day switch
    {
        DayOfWeek.Saturday => "شنبه",
        DayOfWeek.Sunday => "یکشنبه",
        DayOfWeek.Monday => "دوشنبه",
        DayOfWeek.Tuesday => "سه‌شنبه",
        DayOfWeek.Wednesday => "چهارشنبه",
        DayOfWeek.Thursday => "پنجشنبه",
        DayOfWeek.Friday => "جمعه",
        _ => string.Empty
    };
}
