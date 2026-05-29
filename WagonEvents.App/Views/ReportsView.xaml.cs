using System.Windows;
using System.Windows.Controls;
using WagonEvents.App.ViewModels;

namespace WagonEvents.App.Views;

/// <summary>
/// نمای گزارش‌ها
/// </summary>
public partial class ReportsView : UserControl
{
    public ReportsView()
    {
        InitializeComponent();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            if (DataContext is ReportsViewModel viewModel)
                await viewModel.LoadLookupsAsync();
        }
        catch
        {
            // ViewModel handles expected data/connection errors; this prevents UI shutdown on unexpected load failures.
        }
    }
}
