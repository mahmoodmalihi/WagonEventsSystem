using WagonEvents.Core.Models;
using WagonEvents.Core.Validation;

namespace WagonEvents.Tests;

/// <summary>
/// تست‌های واحد برای WagonEventValidator
/// </summary>
public class WagonEventValidatorTests
{
    private static WagonEvent CreateValidStopEvent()
    {
        return new WagonEvent
        {
            EventDate = new DateTime(2025, 12, 19),
            WagonNumber = "12345",
            Status = "Stop",
            StatusSub1 = "sub1",
            StatusSub2 = "sub2",
            StatusSub3 = "sub3",
            CompanyContractorRole = "بهره بردار",
            RouteCode = null,
            FromStation = null,
            ToStation = null,
            DistanceKm = 0
        };
    }

    private static WagonEvent CreateValidActiveEvent()
    {
        return new WagonEvent
        {
            EventDate = new DateTime(2025, 12, 19),
            WagonNumber = "12345",
            Status = "Active",
            StatusSub1 = "sub1",
            StatusSub2 = "sub2",
            StatusSub3 = "sub3",
            CompanyContractorRole = "تعمیرات",
            RouteCode = 101,
            FromStation = "تهران",
            ToStation = "اصفهان",
            DistanceKm = 500
        };
    }

    [Fact]
    public void Validate_ValidStopEvent_ReturnsSuccess()
    {
        var model = CreateValidStopEvent();
        var result = WagonEventValidator.Validate(model);
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_InvalidStopEvent_WithRouteData_ReturnsFailure()
    {
        var model = CreateValidStopEvent();
        model.RouteCode = 101;
        model.FromStation = "تهران";
        model.ToStation = "اصفهان";
        model.DistanceKm = 500;

        var result = WagonEventValidator.Validate(model);

        Assert.False(result.IsValid);
        Assert.Contains("برای وضعیت توقف، اطلاعات مسیر نباید تکمیل شود.", result.Errors);
    }

    [Fact]
    public void Validate_ValidActiveEvent_ReturnsSuccess()
    {
        var model = CreateValidActiveEvent();
        var result = WagonEventValidator.Validate(model);
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_InvalidActiveEvent_WithoutRoute_ReturnsFailure()
    {
        var model = CreateValidActiveEvent();
        model.RouteCode = null;
        model.FromStation = null;
        model.ToStation = null;
        model.DistanceKm = 0;

        var result = WagonEventValidator.Validate(model);

        Assert.False(result.IsValid);
        Assert.Contains("برای وضعیت فعال یا اجاره، تکمیل اطلاعات مسیر الزامی است.", result.Errors);
    }

    [Fact]
    public void Validate_InvalidCompanyContractorRole_ReturnsFailure()
    {
        var model = CreateValidActiveEvent();
        model.CompanyContractorRole = "سایر";

        var result = WagonEventValidator.Validate(model);

        Assert.False(result.IsValid);
        Assert.Contains("نقش شرکت باید بهره بردار یا تعمیرات باشد.", result.Errors);
    }

    [Fact]
    public void Validate_RentalEventWithoutRoute_ReturnsFailure()
    {
        var model = CreateValidStopEvent();
        model.Status = "Active";
        model.StatusSub1 = "اجاره";

        var result = WagonEventValidator.Validate(model);

        Assert.False(result.IsValid);
        Assert.Contains("برای وضعیت فعال یا اجاره، تکمیل اطلاعات مسیر الزامی است.", result.Errors);
    }

    [Fact]
    public void Validate_EmptyWagonNumber_ReturnsFailure()
    {
        var model = CreateValidStopEvent();
        model.WagonNumber = string.Empty;

        var result = WagonEventValidator.Validate(model);

        Assert.False(result.IsValid);
        Assert.Contains("شماره واگن الزامی است.", result.Errors);
    }

    [Fact]
    public void Validate_DefaultEventDate_ReturnsFailure()
    {
        var model = CreateValidStopEvent();
        model.EventDate = default;

        var result = WagonEventValidator.Validate(model);

        Assert.False(result.IsValid);
        Assert.Contains("تاریخ رویداد الزامی است.", result.Errors);
    }

    [Fact]
    public void Validate_EmptyStatus_ReturnsFailure()
    {
        var model = CreateValidStopEvent();
        model.Status = string.Empty;

        var result = WagonEventValidator.Validate(model);

        Assert.False(result.IsValid);
        Assert.Contains("وضعیت اصلی الزامی است.", result.Errors);
    }

    [Fact]
    public void Validate_InvalidStatusValue_ReturnsFailure()
    {
        var model = CreateValidStopEvent();
        model.Status = "InvalidStatus";

        var result = WagonEventValidator.Validate(model);

        Assert.False(result.IsValid);
        Assert.Contains("وضعیت باید Active یا Stop باشد.", result.Errors);
    }

    [Fact]
    public void Validate_ActiveEvent_WithOnlyRouteCodeMissing_ReturnsFailure()
    {
        var model = CreateValidActiveEvent();
        model.RouteCode = null;

        var result = WagonEventValidator.Validate(model);

        Assert.False(result.IsValid);
        Assert.Contains("برای وضعیت فعال یا اجاره، تکمیل اطلاعات مسیر الزامی است.", result.Errors);
    }

    [Fact]
    public void Validate_ActiveEvent_WithOnlyDistanceZero_ReturnsFailure()
    {
        var model = CreateValidActiveEvent();
        model.DistanceKm = 0;

        var result = WagonEventValidator.Validate(model);

        Assert.False(result.IsValid);
        Assert.Contains("برای وضعیت فعال یا اجاره، تکمیل اطلاعات مسیر الزامی است.", result.Errors);
    }
}
