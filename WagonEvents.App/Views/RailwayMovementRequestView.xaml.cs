using System.Windows.Controls;
using WagonEvents.App.ViewModels;

namespace WagonEvents.App.Views;

public partial class RailwayMovementRequestView : UserControl
{
    public RailwayMovementRequestView()
    {
        InitializeComponent();
    }

    private async void UserControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is RailwayMovementRequestViewModel vm)
            await vm.LoadAsync();
    }
}
