using Microsoft.Extensions.DependencyInjection;
using WagonEvents.App.ViewModels;

namespace WagonEvents.App.Services;

/// <summary>
/// سرویس ناوبری اصلی برنامه
/// </summary>
public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public event Action<object>? CurrentViewModelChanged;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TViewModel>() where TViewModel : class
    {
        var viewModel = _serviceProvider.GetRequiredService<TViewModel>();
        CurrentViewModelChanged?.Invoke(viewModel);
    }

    public void NavigateToDashboard()
    {
        NavigateTo<DashboardViewModel>();
    }

    public void NavigateToEventList()
    {
        NavigateTo<EventListViewModel>();
    }

    public void NavigateToEventForm()
    {
        NavigateTo<EventFormViewModel>();
    }

    public void NavigateToReports()
    {
        NavigateTo<ReportsViewModel>();
    }

    public void NavigateToMasterData()
    {
        NavigateTo<MasterDataViewModel>();
    }

    public void NavigateToDatabaseSettings()
    {
        NavigateTo<DatabaseSettingsViewModel>();
    }
}
