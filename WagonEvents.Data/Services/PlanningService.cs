using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.DTOs;
using WagonEvents.Core.Helpers;
using WagonEvents.Core.Models;
using WagonEvents.Core.Validation;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

public class PlanningService : IPlanningService
{
    private readonly AppDbContext _context;

    public PlanningService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<RailwayMovementRequest>> GetRailwayMovementRequestsAsync() =>
        await _context.RailwayMovementRequests.AsNoTracking()
            .OrderByDescending(x => x.RequestDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync();

    public async Task<RailwayMovementRequest> SaveRailwayMovementRequestAsync(RailwayMovementRequest request)
    {
        if (request.RequestDate == default)
            throw new InvalidOperationException("تاریخ برنامه الزامی است.");
        if (string.IsNullOrWhiteSpace(request.TrainNumber))
            throw new InvalidOperationException("شماره قطار الزامی است.");
        if (request.RouteId <= 0)
            throw new InvalidOperationException("کد مسیر را از فهرست انتخاب کنید.");
        if (request.RequiredWagonCount <= 0)
            throw new InvalidOperationException("تعداد واگن مورد نیاز باید بزرگتر از صفر باشد.");

        request.CreatedAt = request.CreatedAt == default ? DateTime.UtcNow : request.CreatedAt;
        _context.RailwayMovementRequests.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<IReadOnlyList<MovementPlan>> GetPendingMovementPlansAsync(DateTime upToDate) =>
        await _context.MovementPlans.AsNoTracking()
            .Where(x => x.PlanDate <= upToDate.Date && !x.IsConvertedToEvent && x.PlanStatus != "لغو شده")
            .OrderBy(x => x.PlanDate)
            .ThenBy(x => x.TrainNumber)
            .ToListAsync();

    public async Task<IReadOnlyList<PlanningCartableItemDto>> GetCartableAsync(DateTime upToDate)
    {
        var items = new List<PlanningCartableItemDto>();
        items.AddRange(await _context.MovementPlans.AsNoTracking()
            .Where(x => x.PlanDate <= upToDate.Date && !x.IsConvertedToEvent && x.PlanStatus != "لغو شده")
            .Select(x => new PlanningCartableItemDto
            {
                SourceType = "MovementPlan",
                SourceId = x.Id,
                Date = x.PlanDate,
                DatePersian = PersianDateHelper.ToPersianDate(x.PlanDate),
                Title = x.TrainNumber + " - " + x.WagonNumberSnapshot,
                Status = x.PlanStatus,
                Description = x.FromStationSnapshot + " به " + x.ToStationSnapshot
            })
            .ToListAsync());

        items.AddRange(await _context.WagonRentalPlans.AsNoTracking()
            .Where(x => !x.IsConvertedToEvent && x.RentalStatus != "لغو شده")
            .Select(x => new PlanningCartableItemDto
            {
                SourceType = "RentalPlan",
                SourceId = x.Id,
                Date = x.StartDate,
                DatePersian = PersianDateHelper.ToPersianDate(x.StartDate),
                Title = x.RentalTypeSnapshot + " - " + x.WagonNumberSnapshot,
                Status = x.RentalStatus,
                Description = x.RentalDirection == "In" ? "اجاره دریافتی" : "اجاره واگذاری"
            })
            .ToListAsync());

        items.AddRange(await _context.WagonMaintenancePlans.AsNoTracking()
            .Where(x => !x.IsConvertedToEvent && x.MaintenanceStatus != "لغو شده")
            .Select(x => new PlanningCartableItemDto
            {
                SourceType = "MaintenancePlan",
                SourceId = x.Id,
                Date = x.StartDate,
                DatePersian = PersianDateHelper.ToPersianDate(x.StartDate),
                Title = x.MaintenanceType + " - " + x.WagonNumberSnapshot,
                Status = x.MaintenanceStatus,
                Description = x.StatusSub1 + " / " + x.StatusSub2 + " / " + x.StatusSub3
            })
            .ToListAsync());

        return items.OrderBy(x => x.Date).ToList();
    }

    public async Task<int> ConfirmMovementPlansAsync(IEnumerable<int> ids)
    {
        var idSet = ids.ToHashSet();
        var plans = await _context.MovementPlans.Where(x => idSet.Contains(x.Id) && !x.IsConvertedToEvent).ToListAsync();
        foreach (var plan in plans)
        {
            plan.IsConfirmed = true;
            plan.PlanStatus = "تأیید شده";
        }

        await _context.SaveChangesAsync();
        return plans.Count;
    }

    public async Task<int> ConvertConfirmedMovementPlansAsync(IEnumerable<int> ids)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var idSet = ids.ToHashSet();
        var plans = await _context.MovementPlans
            .Where(x => idSet.Contains(x.Id) && x.IsConfirmed && !x.IsConvertedToEvent && x.PlanStatus != "لغو شده")
            .ToListAsync();

        foreach (var plan in plans)
        {
            var isRental = plan.MovementStatusType == "اجاره";
            var wagonEvent = new WagonEvent
            {
                EventDate = plan.PlanDate,
                WagonId = plan.WagonId,
                WagonNumber = plan.WagonNumberSnapshot,
                WagonType = plan.WagonTypeSnapshot,
                RouteId = plan.RouteId,
                RouteCode = plan.RouteCode,
                FromStationId = plan.FromStationId,
                ToStationId = plan.ToStationId,
                FromStation = plan.FromStationSnapshot,
                ToStation = plan.ToStationSnapshot,
                DistanceKm = plan.DistanceKm,
                ContractorId = plan.ContractorId,
                CompanyContractor = plan.ContractorSnapshot,
                CompanyContractorRole = "بهره بردار",
                Status = "Active",
                StatusSub1 = isRental ? "اجاره" : "فعال",
                StatusSub2 = isRental ? "اجاره" : "فعال",
                StatusSub3 = isRental ? "اجاره" : "فعال",
                CreatedAt = DateTime.UtcNow,
                Description = "تبدیل از برنامه تخصیص ناوگان. " + plan.Description
            };

            var validation = WagonEventValidator.Validate(wagonEvent);
            if (!validation.IsValid)
                throw new InvalidOperationException(validation.ErrorMessage);

            _context.WagonEvents.Add(wagonEvent);
            await _context.SaveChangesAsync();

            plan.IsConvertedToEvent = true;
            plan.ConvertedEventId = wagonEvent.EventId;
            plan.PlanStatus = "تبدیل شده به رویداد";
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return plans.Count;
    }

    public async Task<int> GenerateCatchUpPlansAsync(DateTime upToDate)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var count = 0;
        var programs = await _context.MovementPrograms
            .Include(x => x.Legs)
            .Include(x => x.Wagons)
            .Where(x => x.ProgramStatus == "فعال" || x.ProgramStatus == "تأیید شده")
            .ToListAsync();

        foreach (var program in programs)
        {
            var start = program.StartDate ?? program.SingleDate ?? DateTime.Today;
            for (var date = start.Date; date <= upToDate.Date; date = date.AddDays(1))
            {
                foreach (var leg in program.Legs.OrderBy(x => x.SequenceNo))
                foreach (var wagon in program.Wagons.Where(x => x.IsActive))
                {
                    var exists = await _context.MovementPlans.AnyAsync(x =>
                        x.MovementProgramId == program.Id &&
                        x.MovementProgramLegId == leg.Id &&
                        x.WagonId == wagon.WagonId &&
                        x.PlanDate == date);
                    if (exists)
                        continue;

                    _context.MovementPlans.Add(new MovementPlan
                    {
                        MovementProgramId = program.Id,
                        MovementProgramLegId = leg.Id,
                        PlanDate = date,
                        BaseDate = date,
                        WagonId = wagon.WagonId,
                        WagonNumberSnapshot = wagon.WagonNumberSnapshot,
                        WagonTypeSnapshot = wagon.WagonTypeSnapshot,
                        TrainNumber = leg.TrainNumber,
                        RouteId = leg.RouteId,
                        RouteCode = leg.RouteCode,
                        FromStationId = leg.FromStationId,
                        ToStationId = leg.ToStationId,
                        FromStationSnapshot = leg.FromStationSnapshot,
                        ToStationSnapshot = leg.ToStationSnapshot,
                        DistanceKm = leg.DistanceKm,
                        DepartureDate = date.AddDays(leg.DepartureDayOffset),
                        DepartureTime = leg.DepartureTime,
                        ArrivalDate = date.AddDays(leg.ArrivalDayOffset),
                        ArrivalTime = leg.ArrivalTime,
                        MovementStatusType = leg.MovementStatusType,
                        PlanStatus = "پیشنهادی",
                        CreatedAt = DateTime.UtcNow
                    });
                    count++;
                }
            }
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return count;
    }
}
