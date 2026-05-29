using WagonEvents.Core.Models;
using WagonEvents.Core.Common;

namespace WagonEvents.Core.Validation;

/// <summary>
/// اعتبارسنجی رویداد واگن
/// </summary>
public static class WagonEventValidator
{
    /// <summary>
    /// اعتبارسنجی مدل رویداد واگن
    /// </summary>
    public static ValidationResult Validate(WagonEvent model)
    {
        var errors = new List<string>();

        // 1. EventDate is required
        if (model.EventDate == default)
            errors.Add("تاریخ رویداد الزامی است.");

        // 2. WagonNumber is required
        if (string.IsNullOrWhiteSpace(model.WagonNumber))
            errors.Add("شماره واگن الزامی است.");

        // 3. Status is required
        if (string.IsNullOrWhiteSpace(model.Status))
            errors.Add("وضعیت اصلی الزامی است.");

        // 4. Status must be Active or Stop
        if (!string.IsNullOrWhiteSpace(model.Status) &&
            model.Status != "Active" &&
            model.Status != "Stop")
            errors.Add("وضعیت باید Active یا Stop باشد.");

        // 5. StatusSub1 is required
        if (string.IsNullOrWhiteSpace(model.StatusSub1))
            errors.Add("زیروضعیت 1 الزامی است.");

        // 6. StatusSub2 is required
        if (string.IsNullOrWhiteSpace(model.StatusSub2))
            errors.Add("زیروضعیت 2 الزامی است.");

        // 7. StatusSub3 is required
        if (string.IsNullOrWhiteSpace(model.StatusSub3))
            errors.Add("زیروضعیت 3 الزامی است.");

        // 8. CompanyContractorRole is required
        if (string.IsNullOrWhiteSpace(model.CompanyContractorRole))
            errors.Add("نقش شرکت پیمانکار الزامی است.");

        // 9. CompanyContractorRole must be بهره بردار or تعمیرات
        if (!string.IsNullOrWhiteSpace(model.CompanyContractorRole) &&
            model.CompanyContractorRole != "بهره بردار" &&
            model.CompanyContractorRole != "تعمیرات")
            errors.Add("نقش شرکت باید بهره بردار یا تعمیرات باشد.");

        // Stop rules
        if (model.Status == "Stop")
        {
            bool hasRouteData = model.RouteCode is not null && model.RouteCode != 0
                || !string.IsNullOrWhiteSpace(model.FromStation)
                || !string.IsNullOrWhiteSpace(model.ToStation)
                || model.DistanceKm != 0;

            if (hasRouteData)
                errors.Add("برای وضعیت توقف، اطلاعات مسیر نباید تکمیل شود.");
        }

        var isRental = model.StatusSub1 == "اجاره" || model.StatusSub2 == "اجاره" || model.StatusSub3 == "اجاره";

        // Active and rental rules
        if (model.Status == "Active" || isRental)
        {
            bool missingRouteData = model.RouteCode is null || model.RouteCode == 0
                || string.IsNullOrWhiteSpace(model.FromStation)
                || string.IsNullOrWhiteSpace(model.ToStation)
                || model.DistanceKm <= 0;

            if (missingRouteData)
                errors.Add("برای وضعیت فعال یا اجاره، تکمیل اطلاعات مسیر الزامی است.");
        }

        return errors.Count == 0
            ? ValidationResult.Success()
            : ValidationResult.Failure(errors);
    }
}
