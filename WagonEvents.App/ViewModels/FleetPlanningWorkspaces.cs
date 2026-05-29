using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WagonEvents.Core.DTOs;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

public partial class FleetWorkspaceViewModel : ViewModelBase
{
    [ObservableProperty] private string pageTitle = string.Empty;
    [ObservableProperty] private string pageDescription = string.Empty;
    [ObservableProperty] private string message = string.Empty;

    public ObservableCollection<string> Actions { get; } = new();

    public FleetWorkspaceViewModel(string title, string description, params string[] actions)
    {
        PageTitle = title;
        PageDescription = description;
        foreach (var action in actions)
            Actions.Add(action);
    }
}

public class FleetAllocationViewModel : FleetWorkspaceViewModel
{
    public FleetAllocationViewModel() : base(
        "تخصیص واگن",
        "انتخاب برنامه اعلامی یا برنامه حرکت، کنترل تعداد مورد نیاز و تخصیص واگن اصلی، رزرو و جایگزین.",
        "نمایش واگن‌های آماده تخصیص",
        "ثبت تخصیص اصلی",
        "ثبت واگن رزرو",
        "ثبت واگن جایگزین")
    {
    }
}

public class ReserveWagonsViewModel : FleetWorkspaceViewModel
{
    public ReserveWagonsViewModel() : base("واگن‌های رزرو", "کنترل و گزارش واگن‌های رزرو شده برای برنامه‌های حرکت.", "بروزرسانی", "آزادسازی رزرو", "ارسال به کارتابل")
    {
    }
}

public class RentalPlanViewModel : FleetWorkspaceViewModel
{
    public RentalPlanViewModel() : base("برنامه اجاره واگن", "ثبت اجاره دریافتی و اجاره واگذاری بدون تبدیل خودکار به رویداد.", "ثبت اجاره دریافتی", "ثبت اجاره واگذاری", "ارسال برای تأیید", "تبدیل تأییدشده به رویداد")
    {
    }
}

public class MaintenancePlanViewModel : FleetWorkspaceViewModel
{
    public MaintenancePlanViewModel() : base("برنامه تعمیرات و خواب واگن", "ثبت دوره‌های تعمیرات و خواب که واگن را برای تخصیص ناموجود می‌کند.", "ثبت برنامه تعمیرات", "ثبت توقف", "ارسال به کارتابل")
    {
    }
}

public class DetachmentReplacementViewModel : FleetWorkspaceViewModel
{
    public DetachmentReplacementViewModel() : base("ثبت انفصال و جایگزینی", "ثبت انفصال برنامه‌ریزی‌شده یا اضطراری و کنترل واگن جایگزین.", "ثبت انفصال", "ثبت توقف", "انتخاب جایگزین", "ارسال به کارتابل")
    {
    }
}

public partial class PlanningCartableViewModel : ViewModelBase
{
    private readonly IPlanningService _planningService;

    [ObservableProperty] private DateTime? selectedDate = DateTime.Today;
    [ObservableProperty] private string message = string.Empty;
    public ObservableCollection<PlanningCartableItemDto> Items { get; } = new();

    public PlanningCartableViewModel(IPlanningService planningService)
    {
        _planningService = planningService;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        Items.Clear();
        foreach (var item in await _planningService.GetCartableAsync(SelectedDate ?? DateTime.Today))
            Items.Add(item);

        Message = Items.Any(x => x.Status is "پیشنهادی" or "در حال تخصیص")
            ? "برنامه‌های تولیدنشده یا تأییدنشده برای روزهای قبل وجود دارد."
            : string.Empty;
    }

    [RelayCommand]
    private async Task GenerateCatchUpAsync()
    {
        var count = await _planningService.GenerateCatchUpPlansAsync(SelectedDate ?? DateTime.Today);
        Message = $"{count} ردیف برنامه عقب‌افتاده به صورت پیشنهادی تولید شد. رویداد واقعی ایجاد نشد.";
        await LoadAsync();
    }
}

public class PlanningReportsViewModel : FleetWorkspaceViewModel
{
    public PlanningReportsViewModel() : base(
        "گزارش‌های سیر و تخصیص",
        "گزارش برنامه اعلامی راه‌آهن، تخصیص، رزرو، انفصال، جایگزینی، اجاره، تعمیرات، آماده سیر و خروجی اعلام به راه‌آهن.",
        "گزارش برنامه اعلامی راه‌آهن",
        "گزارش تخصیص واگن به قطار",
        "گزارش واگن‌های رزرو",
        "خروجی اعلام به راه‌آهن")
    {
    }
}
