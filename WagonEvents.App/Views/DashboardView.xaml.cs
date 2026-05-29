using System.Windows.Controls;
using WagonEvents.App.ViewModels;

namespace WagonEvents.App.Views;

/// <summary>
/// نمای داشبورد اصلی
/// </summary>
public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
    }

    private async void UserControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is DashboardViewModel viewModel)
            await viewModel.RefreshDashboardAsync();
    }
}
