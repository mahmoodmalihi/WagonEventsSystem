using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WagonEvents.Core.DTOs;
using WagonEvents.Data.Services;

namespace WagonEvents.App.ViewModels;

public partial class MasterDataViewModel : ViewModelBase
{
    private readonly IMasterDataCrudService _crudService;

    public ObservableCollection<MasterDataSection> Sections { get; } = new()
    {
        new("WagonTypes", "نوع واگن"),
        new("Wagons", "شماره واگن"),
        new("StatusLevel1", "دسته وضعیت"),
        new("StatusLevel2", "زیر دسته وضعیت"),
        new("StatusLevel3", "شرح وضعیت"),
        new("Stations", "ایستگاه‌ها"),
        new("Routes", "مسیرها"),
        new("Contractors", "شرکت پیمانکار یا بهره‌بردار"),
        new("CompanyRoles", "نقش شرکت"),
        new("ExactLocations", "محل دقیق")
    };

    [ObservableProperty]
    private MasterDataSection? selectedSection;

    [ObservableProperty]
    private ObservableCollection<LookupItemDto> items = new();

    [ObservableProperty]
    private LookupItemDto? selectedItem;

    [ObservableProperty]
    private string titleInput = string.Empty;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private string message = string.Empty;

    public MasterDataViewModel(IMasterDataCrudService crudService)
    {
        _crudService = crudService;
        SelectedSection = Sections.First();
    }

    partial void OnSelectedSectionChanged(MasterDataSection? value)
    {
        TitleInput = string.Empty;
        SelectedItem = null;
        _ = RefreshAsync();
    }

    partial void OnSelectedItemChanged(LookupItemDto? value)
    {
        TitleInput = value?.Title ?? string.Empty;
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try
        {
            if (SelectedSection is null)
                return;

            if (!SupportsGenericCrud(SelectedSection.Key))
            {
                Items = new ObservableCollection<LookupItemDto>();
                Message = "مدیریت کامل این بخش در نسخه فعلی نیازمند فرم تخصصی است.";
                return;
            }

            var result = await _crudService.SearchAsync(SelectedSection.Key, SearchText);
            Items = new ObservableCollection<LookupItemDto>(result);
            if (string.IsNullOrWhiteSpace(Message))
                Message = string.Empty;
        }
        catch (Exception ex)
        {
            Items = new ObservableCollection<LookupItemDto>();
            Message = GetFriendlyErrorMessage(ex);
        }
    }

    [RelayCommand]
    private async Task SearchAsync() => await RefreshAsync();

    [RelayCommand]
    private async Task ClearFilterAsync()
    {
        SearchText = string.Empty;
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        try
        {
            if (SelectedSection is null)
                return;

            if (!SupportsGenericCrud(SelectedSection.Key))
            {
                Message = "برای این بخش از اطلاعات پایه، فرم تخصصی در مرحله بعد تکمیل می‌شود.";
                return;
            }

            var result = await _crudService.CreateAsync(SelectedSection.Key, TitleInput);
            Message = result.IsSuccess ? "رکورد با موفقیت ذخیره شد." : result.ErrorMessage ?? "خطا در ذخیره.";
            if (result.IsSuccess)
                TitleInput = string.Empty;
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            Message = GetFriendlyErrorMessage(ex);
        }
    }

    [RelayCommand]
    private async Task EditAsync()
    {
        try
        {
            if (SelectedSection is null || SelectedItem is null)
                return;

            if (!SupportsGenericCrud(SelectedSection.Key))
            {
                Message = "برای این بخش از اطلاعات پایه، فرم تخصصی در مرحله بعد تکمیل می‌شود.";
                return;
            }

            var result = await _crudService.UpdateAsync(SelectedSection.Key, SelectedItem.Id, TitleInput);
            Message = result.IsSuccess ? "رکورد با موفقیت ویرایش شد." : result.ErrorMessage ?? "خطا در ویرایش.";
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            Message = GetFriendlyErrorMessage(ex);
        }
    }

    [RelayCommand]
    private async Task DeactivateAsync()
    {
        try
        {
            if (SelectedSection is null || SelectedItem is null)
                return;

            if (!SupportsGenericCrud(SelectedSection.Key))
            {
                Message = "برای این بخش از اطلاعات پایه، فرم تخصصی در مرحله بعد تکمیل می‌شود.";
                return;
            }

            var result = await _crudService.DeactivateAsync(SelectedSection.Key, SelectedItem.Id);
            Message = result.IsSuccess ? "رکورد با موفقیت غیرفعال شد." : result.ErrorMessage ?? "خطا در غیرفعال کردن.";
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            Message = GetFriendlyErrorMessage(ex);
        }
    }

    [RelayCommand]
    private async Task ReactivateAsync()
    {
        try
        {
            if (SelectedSection is null || SelectedItem is null)
                return;

            if (!SupportsGenericCrud(SelectedSection.Key))
            {
                Message = "برای این بخش از اطلاعات پایه، فرم تخصصی در مرحله بعد تکمیل می‌شود.";
                return;
            }

            var result = await _crudService.ActivateAsync(SelectedSection.Key, SelectedItem.Id);
            Message = result.IsSuccess ? "رکورد با موفقیت فعال شد." : result.ErrorMessage ?? "خطا در فعال کردن.";
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            Message = GetFriendlyErrorMessage(ex);
        }
    }

    private static bool SupportsGenericCrud(string key) =>
        key is "WagonTypes" or "Stations" or "Contractors" or "CompanyRoles" or "ExactLocations";

    private static string GetFriendlyErrorMessage(Exception ex)
    {
        var message = ex.GetBaseException().Message;
        if (message.Contains("Invalid object name", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("doesn't exist", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("no such table", StringComparison.OrdinalIgnoreCase))
            return "جدول‌های اطلاعات پایه در دیتابیس وجود ندارند. ابتدا از صفحه تنظیمات دیتابیس گزینه ایجاد / بروزرسانی جداول را اجرا کنید.";

        if (message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("unique", StringComparison.OrdinalIgnoreCase))
            return "این مقدار قبلاً ثبت شده است.";

        return $"خطا در عملیات اطلاعات پایه: {message}";
    }
}

public record MasterDataSection(string Key, string Title);
