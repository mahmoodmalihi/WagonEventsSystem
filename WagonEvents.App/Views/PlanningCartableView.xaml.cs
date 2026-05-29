using System.Windows.Controls;
using WagonEvents.App.ViewModels;

namespace WagonEvents.App.Views;

public partial class PlanningCartableView : UserControl
{
    public PlanningCartableView()
    {
        InitializeComponent();
    }

    private async void UserControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is PlanningCartableViewModel vm)
            await vm.LoadAsync();
    }
}
