using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.DTOs;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

public class WagonAvailabilityService : IWagonAvailabilityService
{
    private readonly AppDbContext _context;

    public WagonAvailabilityService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<WagonAvailabilityDto>> GetAllAvailabilityAsync(DateTime date)
    {
        var wagons = await _context.Wagons.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.WagonNumber)
            .Select(x => new { x.Id, x.WagonNumber })
            .ToListAsync();

        var result = new List<WagonAvailabilityDto>();
        foreach (var wagon in wagons)
            result.Add(await GetAvailabilityAsync(wagon.Id, date));

        return result;
    }

    public async Task<WagonAvailabilityDto> GetAvailabilityAsync(int wagonId, DateTime date, DateTime? startDateTime = null, DateTime? endDateTime = null)
    {
        date = date.Date;
        var wagon = await _context.Wagons.AsNoTracking().FirstOrDefaultAsync(x => x.Id == wagonId);
        if (wagon is null)
            return Result(wagonId, string.Empty, "نامشخص", false, "واگن در اطلاعات پایه یافت نشد.");

        if (await _context.WagonEvents.AsNoTracking().AnyAsync(x => x.WagonId == wagonId && x.EventDate == date && x.Status == "Stop"))
            return Result(wagonId, wagon.WagonNumber, "متوقف", false, "برای این تاریخ رویداد توقف ثبت شده است.");

        if (await _context.WagonMaintenancePlans.AsNoTracking().AnyAsync(x => x.WagonId == wagonId && x.StartDate <= date && x.EndDate >= date && x.MaintenanceStatus != "لغو شده"))
            return Result(wagonId, wagon.WagonNumber, "در تعمیرات", false, "واگن در بازه تعمیرات یا خواب قرار دارد.");

        if (await _context.WagonRentalPlans.AsNoTracking().AnyAsync(x => x.WagonId == wagonId && x.RentalDirection == "Out" && x.StartDate <= date && x.EndDate >= date && x.RentalStatus != "لغو شده"))
            return Result(wagonId, wagon.WagonNumber, "اجاره واگذاری", false, "واگن در بازه اجاره واگذاری است.");

        var movementConflict = await _context.MovementPlans.AsNoTracking()
            .AnyAsync(x => x.WagonId == wagonId && x.PlanDate == date && x.PlanStatus != "لغو شده" && x.AllocationType != "رزرو");
        if (movementConflict)
            return Result(wagonId, wagon.WagonNumber, "تخصیص‌یافته به برنامه دیگر", false, "برای این تاریخ برنامه سیر فعال یا پیشنهادی وجود دارد.");

        var allocationConflict = await _context.FleetAllocations.AsNoTracking()
            .AnyAsync(x => x.WagonId == wagonId && x.AllocationStatus != "لغو شده" && !x.IsReserve);
        if (allocationConflict)
            return Result(wagonId, wagon.WagonNumber, "تخصیص‌یافته به برنامه دیگر", false, "واگن در تخصیص ناوگان استفاده شده است.");

        var reserve = await _context.MovementPlans.AsNoTracking()
            .AnyAsync(x => x.WagonId == wagonId && x.PlanDate == date && x.PlanStatus != "لغو شده" && x.AllocationType == "رزرو")
            || await _context.FleetAllocations.AsNoTracking().AnyAsync(x => x.WagonId == wagonId && x.IsReserve && x.AllocationStatus != "لغو شده");
        if (reserve)
            return Result(wagonId, wagon.WagonNumber, "رزرو برنامه دیگر", false, "واگن به عنوان رزرو برنامه دیگری ثبت شده است.");

        var incomingRental = await _context.WagonRentalPlans.AsNoTracking()
            .AnyAsync(x => x.WagonId == wagonId && x.RentalDirection == "In" && x.StartDate <= date && x.EndDate >= date && x.RentalStatus != "لغو شده");
        if (incomingRental)
            return Result(wagonId, wagon.WagonNumber, "اجاره دریافتی قابل استفاده", true, "واگن اجاره دریافتی است و مانع بالاتری ندارد.");

        return Result(wagonId, wagon.WagonNumber, "آماده تخصیص", true, "واگن برای تخصیص آماده است.");
    }

    private static WagonAvailabilityDto Result(int wagonId, string wagonNumber, string status, bool available, string reason) => new()
    {
        WagonId = wagonId,
        WagonNumber = wagonNumber,
        Status = status,
        IsAvailable = available,
        Reason = reason
    };
}
