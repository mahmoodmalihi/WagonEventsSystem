namespace WagonEvents.App.Services;

/// <summary>
/// اینترفیس سرویس ناوبری بین صفحات
/// </summary>
public interface INavigationService
{
    event Action<object>? CurrentViewModelChanged;

    void NavigateTo<TViewModel>() where TViewModel : class;

    void NavigateToDashboard();

    void NavigateToEventList();

    void NavigateToEventForm();

    void NavigateToReports();

    void NavigateToMasterData();

    void NavigateToDatabaseSettings();

    void NavigateToRailwayMovementRequests();

    void NavigateToMovementPlanCreate();

    void NavigateToFleetAllocation();

    void NavigateToReserveWagons();

    void NavigateToRentalPlans();

    void NavigateToMaintenancePlans();

    void NavigateToDetachmentReplacement();

    void NavigateToPlanningCartable();

    void NavigateToPlanningReports();
}
