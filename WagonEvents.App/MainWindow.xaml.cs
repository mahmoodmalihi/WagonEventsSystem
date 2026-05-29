using System.Windows;
using WagonEvents.App.ViewModels;

namespace WagonEvents.App;

/// <summary>
/// پنجره اصلی برنامه
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.InitializeStartupAsync();
    }
}
