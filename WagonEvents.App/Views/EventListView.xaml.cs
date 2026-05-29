using System.Windows;
using System.Windows.Controls;
using WagonEvents.App.ViewModels;

namespace WagonEvents.App.Views;

/// <summary>
/// نمای لیست رویدادها
/// </summary>
public partial class EventListView : UserControl
{
    public EventListView()
    {
        InitializeComponent();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            if (DataContext is EventListViewModel viewModel)
                await viewModel.LoadAsync();
        }
        catch
        {
            // ViewModel displays expected data/connection errors; keep the shell alive on unexpected load failures.
        }
    }
}
