using CommunityToolkit.Mvvm.ComponentModel;

namespace WagonEvents.App.ViewModels;

/// <summary>
/// کلاس پایه برای تمام ViewModel‌ها
/// </summary>
public abstract class ViewModelBase : ObservableObject
{
    private bool _isBusy;
    private string _busyMessage = string.Empty;

    /// <summary>آیا عملیاتی در حال انجام است</summary>
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    /// <summary>پیام نمایش در حین انجام عملیات</summary>
    public string BusyMessage
    {
        get => _busyMessage;
        set => SetProperty(ref _busyMessage, value);
    }
}
