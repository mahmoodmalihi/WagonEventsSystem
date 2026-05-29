using System.Windows;
using System.Windows.Controls;
using WagonEvents.App.ViewModels;

namespace WagonEvents.App.Views;

/// <summary>
/// Interaction logic for DatabaseSettingsView.xaml
/// </summary>
public partial class DatabaseSettingsView : UserControl
{
    public DatabaseSettingsView()
    {
        InitializeComponent();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is DatabaseSettingsViewModel viewModel)
            await viewModel.RefreshSampleDataStateAsync();
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is PasswordBox passwordBox && DataContext is DatabaseSettingsViewModel viewModel)
        {
            viewModel.Password = passwordBox.Password;
        }
    }
}
