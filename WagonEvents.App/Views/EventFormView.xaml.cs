using System.Windows;
using System.Windows.Controls;
using WagonEvents.App.ViewModels;

namespace WagonEvents.App.Views;

/// <summary>
/// نمای فرم رویداد واگن
/// </summary>
public partial class EventFormView : UserControl
{
    public EventFormView()
    {
        InitializeComponent();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            if (DataContext is EventFormViewModel viewModel)
                await viewModel.LoadLookupsAsync();
        }
        catch
        {
            // ViewModel displays expected data/connection errors; keep the edit window alive.
        }
    }
}
