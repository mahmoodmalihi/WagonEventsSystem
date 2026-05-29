using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using WagonEvents.Core.Common;
using WagonEvents.Core.Helpers;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

public class SampleDataService : ISampleDataService
{
    public const string SeedKey1404 = "SampleData_1404";
    private const string SampleCreatedBy = "sample-data";
    private const string SampleDescription = "دیتای نمونه سال ۱۴۰۴";

    private readonly AppDbContext _context;

    public SampleDataService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HasSampleData1404Async()
    {
        if (await _context.SampleDataRuns.AnyAsync(x => x.SeedKey == SeedKey1404))
            return true;

        return await HasPartialSampleDataAsync();
    }

    public async Task<OperationResult> CreateSampleData1404Async(string? createdBy)
    {
        if (await _context.SampleDataRuns.AnyAsync(x => x.SeedKey == SeedKey1404))
            return OperationResult.Failure("دیتای نمونه سال ۱۴۰۴ قبلاً ایجاد شده است.");

        if (await HasPartialSampleDataAsync())
            return OperationResult.Failure("بخشی از دیتای نمونه سال ۱۴۰۴ قبلاً در سیستم وجود دارد. برای جلوگیری از تکرار، عملیات ایجاد مجدد انجام نشد.");

        IDbContextTransaction? transaction = null;
        var useTransaction = _context.Database.ProviderName != "Microsoft.EntityFrameworkCore.InMemory";

        try
        {
            if (useTransaction)
                transaction = await _context.Database.BeginTransactionAsync();

            var wagonTypes = await EnsureWagonTypesAsync();
            var roles = await EnsureCompanyRolesAsync();
            var contractors = await EnsureContractorsAsync();
            var stations = await EnsureStationsAsync();
            var routes = await EnsureRoutesAsync(stations);
            var exactLocations = await EnsureExactLocationsAsync();
            var wagons = await EnsureWagonsAsync(wagonTypes);
            var status = await EnsureStatusHierarchyAsync();
            var rentalTypes = await EnsureRentalTypesAsync();

            await CreateEventsAsync(wagons, wagonTypes, roles, contractors, stations, routes, exactLocations, status);
            await CreateRailwayMovementRequestsAsync(routes, wagonTypes);
            var programs = await CreateMovementProgramsAsync(routes, wagons, contractors);
            await CreateMovementPlansAsync(programs, routes, wagons, contractors);
            await CreateFleetAllocationsAsync(wagons);
            await CreateRentalPlansAsync(wagons, routes, contractors, rentalTypes);
            await CreateMaintenancePlansAsync(wagons, contractors, exactLocations);
            await CreateDetachmentsAsync(wagons);

            _context.SampleDataRuns.Add(new SampleDataRun
            {
                SeedKey = SeedKey1404,
                PersianYear = 1404,
                Description = SampleDescription,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            });

            await _context.SaveChangesAsync();

            if (transaction is not null)
                await transaction.CommitAsync();

            return OperationResult.Success();
        }
        catch (Exception ex)
        {
            if (transaction is not null)
                await transaction.RollbackAsync();

            return OperationResult.Failure($"خطا در ایجاد دیتای نمونه سال ۱۴۰۴. جزئیات خطا: {ex.Message}");
        }
        finally
        {
            if (transaction is not null)
                await transaction.DisposeAsync();
        }
    }

    private async Task<bool> HasPartialSampleDataAsync() =>
        await _context.WagonEvents.AnyAsync(x => x.CreatedBy == SampleCreatedBy) ||
        await _context.RailwayMovementRequests.AnyAsync(x => x.CreatedBy == SampleCreatedBy) ||
        await _context.MovementPrograms.AnyAsync(x => x.CreatedBy == SampleCreatedBy) ||
        await _context.MovementPlans.AnyAsync(x => x.CreatedBy == SampleCreatedBy) ||
        await _context.WagonRentalPlans.AnyAsync(x => x.CreatedBy == SampleCreatedBy) ||
        await _context.WagonMaintenancePlans.AnyAsync(x => x.CreatedBy == SampleCreatedBy) ||
        await _context.WagonDetachments.AnyAsync(x => x.CreatedBy == SampleCreatedBy);

    private async Task<Dictionary<string, WagonType>> EnsureWagonTypesAsync()
    {
        var titles = new[] { "Passenger", "Restaurant", "Diesel Generator", "Baggage", "Service" };
        foreach (var title in titles)
        {
            if (!await _context.WagonTypes.AnyAsync(x => x.Title == title))
                _context.WagonTypes.Add(new WagonType { Title = title, CreatedAt = DateTime.UtcNow });
        }

        await _context.SaveChangesAsync();
        return await _context.WagonTypes.Where(x => titles.Contains(x.Title)).ToDictionaryAsync(x => x.Title);
    }

    private async Task<Dictionary<string, CompanyRole>> EnsureCompanyRolesAsync()
    {
        var titles = new[] { "بهره بردار", "تعمیرات" };
        foreach (var title in titles)
        {
            if (!await _context.CompanyRoles.AnyAsync(x => x.Title == title))
                _context.CompanyRoles.Add(new CompanyRole { Title = title, CreatedAt = DateTime.UtcNow });
        }

        await _context.SaveChangesAsync();
        return await _context.CompanyRoles.Where(x => titles.Contains(x.Title)).ToDictionaryAsync(x => x.Title);
    }

    private async Task<List<Contractor>> EnsureContractorsAsync()
    {
        var titles = new[] { "بهره بردار", "نوین صنعت", "نورالرضا", "ریل پرداز سیستم", "ریل پرداز نوآفرین", "تزئینات داخلی بینا", "رجا" };
        foreach (var title in titles)
        {
            if (!await _context.Contractors.AnyAsync(x => x.Title == title))
                _context.Contractors.Add(new Contractor { Title = title, CreatedAt = DateTime.UtcNow });
        }

        await _context.SaveChangesAsync();
        return await _context.Contractors.Where(x => titles.Contains(x.Title)).OrderBy(x => x.Id).ToListAsync();
    }

    private async Task<List<RentalType>> EnsureRentalTypesAsync()
    {
        var rows = new[]
        {
            ("اجاره دریافتی", "In"),
            ("اجاره واگذاری", "Out"),
            ("اجاره موردی دریافتی", "In"),
            ("اجاره موردی واگذاری", "Out"),
            ("اجاره برنامه‌ای دریافتی", "In"),
            ("اجاره برنامه‌ای واگذاری", "Out"),
            ("اجاره غیر برنامه‌ای دریافتی", "In"),
            ("اجاره غیر برنامه‌ای واگذاری", "Out")
        };

        foreach (var (title, direction) in rows)
        {
            if (!await _context.RentalTypes.AnyAsync(x => x.Title == title && x.Direction == direction))
                _context.RentalTypes.Add(new RentalType { Title = title, Direction = direction, CreatedAt = DateTime.UtcNow });
        }

        await _context.SaveChangesAsync();
        return await _context.RentalTypes.Where(x => rows.Select(r => r.Item1).Contains(x.Title)).ToListAsync();
    }

    private async Task<Dictionary<string, Station>> EnsureStationsAsync()
    {
        var titles = new[] { "تهران", "مشهد", "شیراز", "قم", "زنجان", "اصفهان", "تبریز", "یزد", "کرمان", "اهواز" };
        foreach (var title in titles)
        {
            if (!await _context.Stations.AnyAsync(x => x.Title == title))
                _context.Stations.Add(new Station { Title = title, CreatedAt = DateTime.UtcNow });
        }

        await _context.SaveChangesAsync();
        return await _context.Stations.Where(x => titles.Contains(x.Title)).ToDictionaryAsync(x => x.Title);
    }

    private async Task<List<Route>> EnsureRoutesAsync(Dictionary<string, Station> stations)
    {
        var routeSpecs = new[]
        {
            (337, "تهران", "مشهد", 926),
            (524, "تهران", "شیراز", 926),
            (185, "تهران", "قم", 150),
            (353, "تهران", "زنجان", 314),
            (332, "تهران", "اصفهان", 448),
            (410, "مشهد", "تهران", 926),
            (620, "تهران", "تبریز", 736),
            (710, "تهران", "یزد", 624)
        };

        foreach (var (code, from, to, distance) in routeSpecs)
        {
            if (!await _context.Routes.AnyAsync(x => x.RouteCode == code))
            {
                _context.Routes.Add(new Route
                {
                    Title = code.ToString(),
                    RouteCode = code,
                    FromStationId = stations[from].Id,
                    ToStationId = stations[to].Id,
                    DistanceKm = distance,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await _context.SaveChangesAsync();
        var routeCodes = routeSpecs.Select(r => r.Item1).ToList();
        return await _context.Routes
            .Include(x => x.FromStation)
            .Include(x => x.ToStation)
            .Where(x => routeCodes.Contains(x.RouteCode))
            .OrderBy(x => x.RouteCode)
            .ToListAsync();
    }

    private async Task<List<ExactLocation>> EnsureExactLocationsAsync()
    {
        var titles = new[] { "تعمیرگاه", "پارکینگ", "پشت پانل", "کارخانجات رجا", "سالن تعمیرات", "محوطه توقف", "ایستگاه" };
        foreach (var title in titles)
        {
            if (!await _context.ExactLocations.AnyAsync(x => x.Title == title))
                _context.ExactLocations.Add(new ExactLocation { Title = title, CreatedAt = DateTime.UtcNow });
        }

        await _context.SaveChangesAsync();
        return await _context.ExactLocations.Where(x => titles.Contains(x.Title)).OrderBy(x => x.Id).ToListAsync();
    }

    private async Task<List<Wagon>> EnsureWagonsAsync(Dictionary<string, WagonType> wagonTypes)
    {
        var specs = new Dictionary<string, string[]>
        {
            ["Passenger"] = new[] { "901", "902", "903", "904", "905", "906", "907", "908", "909", "910" },
            ["Restaurant"] = new[] { "013", "014", "015", "016", "017" },
            ["Diesel Generator"] = new[] { "027", "028", "029", "030", "031" },
            ["Baggage"] = new[] { "101", "102", "103", "104", "105" },
            ["Service"] = new[] { "201", "202", "203", "204", "205" }
        };

        foreach (var (typeTitle, numbers) in specs)
        {
            foreach (var number in numbers)
            {
                if (!await _context.Wagons.AnyAsync(x => x.WagonNumber == number))
                {
                    _context.Wagons.Add(new Wagon
                    {
                        WagonNumber = number,
                        WagonTypeId = wagonTypes[typeTitle].Id,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        await _context.SaveChangesAsync();
        var wagonNumbers = specs.SelectMany(s => s.Value).ToList();
        return await _context.Wagons.Include(x => x.WagonType).Where(x => wagonNumbers.Contains(x.WagonNumber)).OrderBy(x => x.Id).ToListAsync();
    }

    private async Task<Dictionary<string, (StatusLevel1 Level1, StatusLevel2 Level2, StatusLevel3 Level3)>> EnsureStatusHierarchyAsync()
    {
        var specs = new List<(string Status, string Level1, string Level2, string[] Level3)>
        {
            ("Active", "فعال", "فعال", new[] { "فعال" }),
            ("Active", "اجاره", "اجاره", new[] { "اجاره" }),
            ("Stop", "فنی", "برنامه‌ای", new[] { "سالیانه", "نقاشی", "پروژه", "اورهال", "تزئینات داخلی برنامه ای", "زیرشاسی برنامه ای", "برق و تهویه برنامه ای" }),
            ("Stop", "فنی", "غیر برنامه‌ای", new[] { "چرخی", "ژنراتور", "نشتی", "برقی", "فنر شکسته", "داخلی", "گرمی محور", "لرزش", "دیسک", "ترمز", "شارژر", "کمپرسور", "سرویس", "موتور" }),
            ("Stop", "غیر فنی", "غیر فنی", new[] { "ذخیره", "حذف دستوری", "سانحه" })
        };

        var result = new Dictionary<string, (StatusLevel1, StatusLevel2, StatusLevel3)>();

        foreach (var spec in specs)
        {
            var level1 = await _context.StatusLevel1.FirstOrDefaultAsync(x => x.Status == spec.Status && x.Title == spec.Level1);
            if (level1 is null)
            {
                level1 = new StatusLevel1 { Status = spec.Status, Title = spec.Level1, CreatedAt = DateTime.UtcNow };
                _context.StatusLevel1.Add(level1);
                await _context.SaveChangesAsync();
            }

            var level2 = await _context.StatusLevel2.FirstOrDefaultAsync(x => x.StatusLevel1Id == level1.Id && x.Title == spec.Level2);
            if (level2 is null)
            {
                level2 = new StatusLevel2 { StatusLevel1Id = level1.Id, Title = spec.Level2, CreatedAt = DateTime.UtcNow };
                _context.StatusLevel2.Add(level2);
                await _context.SaveChangesAsync();
            }

            foreach (var level3Title in spec.Level3)
            {
                var level3 = await _context.StatusLevel3.FirstOrDefaultAsync(x => x.StatusLevel2Id == level2.Id && x.Title == level3Title);
                if (level3 is null)
                {
                    level3 = new StatusLevel3 { StatusLevel2Id = level2.Id, Title = level3Title, CreatedAt = DateTime.UtcNow };
                    _context.StatusLevel3.Add(level3);
                    await _context.SaveChangesAsync();
                }

                result[$"{spec.Status}|{spec.Level1}|{spec.Level2}|{level3Title}"] = (level1, level2, level3);
            }
        }

        return result;
    }

    private async Task CreateEventsAsync(
        List<Wagon> wagons,
        Dictionary<string, WagonType> wagonTypes,
        Dictionary<string, CompanyRole> roles,
        List<Contractor> contractors,
        Dictionary<string, Station> stations,
        List<Route> routes,
        List<ExactLocation> exactLocations,
        Dictionary<string, (StatusLevel1 Level1, StatusLevel2 Level2, StatusLevel3 Level3)> status)
    {
        var technicalKeys = status.Keys.Where(x => x.StartsWith("Stop|فنی|", StringComparison.Ordinal)).ToList();
        var nonTechnicalKeys = status.Keys.Where(x => x.StartsWith("Stop|غیر فنی|", StringComparison.Ordinal)).ToList();
        var activeKey = "Active|فعال|فعال|فعال";
        var rentalKey = "Active|اجاره|اجاره|اجاره";

        var events = new List<WagonEvent>();
        for (var i = 0; i < 120; i++)
        {
            var month = i / 10 + 1;
            var day = i % 10 + 1;
            var wagon = wagons[i % wagons.Count];
            var contractor = contractors[i % contractors.Count];
            var exact = exactLocations[i % exactLocations.Count];
            var role = i % 3 == 0 ? roles["تعمیرات"] : roles["بهره بردار"];

            if (i < 45)
            {
                var route = routes[i % routes.Count];
                events.Add(CreateRouteEvent(PersianDateHelper.FromPersianDate($"1404/{month:D2}/{day:D2}"), wagon, contractor, role, exact, route, status[activeKey], "Active"));
            }
            else if (i < 65)
            {
                var route = routes[i % routes.Count];
                events.Add(CreateRouteEvent(PersianDateHelper.FromPersianDate($"1404/{month:D2}/{day:D2}"), wagon, contractor, role, exact, route, status[rentalKey], "Active"));
            }
            else if (i < 100)
            {
                var key = technicalKeys[i % technicalKeys.Count];
                events.Add(CreateStopEvent(PersianDateHelper.FromPersianDate($"1404/{month:D2}/{day:D2}"), wagon, contractor, role, exact, status[key]));
            }
            else
            {
                var key = nonTechnicalKeys[i % nonTechnicalKeys.Count];
                events.Add(CreateStopEvent(PersianDateHelper.FromPersianDate($"1404/{month:D2}/{day:D2}"), wagon, contractor, role, exact, status[key]));
            }
        }

        _context.WagonEvents.AddRange(events);
        await _context.SaveChangesAsync();
    }

    private async Task CreateRailwayMovementRequestsAsync(List<Route> routes, Dictionary<string, WagonType> wagonTypes)
    {
        var trainNumbers = new[] { "366", "367", "524", "525", "185", "353" };
        var requestTypes = new[] { "عادی", "فوق‌العاده", "اصلاحی" };
        var requestStatuses = new[] { "دریافت شده", "در حال تخصیص", "آماده اعلام", "اعلام شده به راه‌آهن", "اصلاح شده", "لغو شده" };
        var requests = new List<RailwayMovementRequest>();

        for (var i = 0; i < 24; i++)
        {
            var route = routes[i % routes.Count];
            var wagonType = wagonTypes.Values.ElementAt(i % wagonTypes.Count);
            requests.Add(new RailwayMovementRequest
            {
                RequestDate = PersianDateHelper.FromPersianDate($"1404/{(i % 12) + 1:D2}/{(i % 20) + 1:D2}"),
                TrainNumber = trainNumbers[i % trainNumbers.Length],
                RouteId = route.Id,
                RouteCode = route.RouteCode,
                FromStationId = route.FromStationId,
                ToStationId = route.ToStationId,
                FromStationSnapshot = route.FromStation?.Title ?? string.Empty,
                ToStationSnapshot = route.ToStation?.Title ?? string.Empty,
                DistanceKm = route.DistanceKm,
                DepartureTime = TimeSpan.FromHours(6 + (i % 12)),
                ArrivalTime = TimeSpan.FromHours((12 + i) % 24),
                ArrivalDayOffset = route.DistanceKm > 700 ? 1 : 0,
                RequiredWagonCount = 4 + (i % 5),
                RequiredWagonTypeId = wagonType.Id,
                RequiredWagonTypeSnapshot = wagonType.Title,
                RequestType = requestTypes[i % requestTypes.Length],
                RequestStatus = requestStatuses[i % requestStatuses.Length],
                CreatedAt = DateTime.UtcNow,
                CreatedBy = SampleCreatedBy,
                Description = SampleDescription
            });
        }

        _context.RailwayMovementRequests.AddRange(requests);
        await _context.SaveChangesAsync();
    }

    private async Task<List<MovementProgram>> CreateMovementProgramsAsync(List<Route> routes, List<Wagon> wagons, List<Contractor> contractors)
    {
        var specs = new[]
        {
            ("برنامه تک‌تاریخ قطار 366", "SingleDate", "تأیید شده"),
            ("برنامه بازه تاریخی قطار 524", "DateRange", "فعال"),
            ("برنامه هر چند روز یک‌بار قطار 185", "EveryNDays", "پیشنهادی"),
            ("برنامه روزهای خاص هفته قطار 353", "SpecificWeekDays", "فعال"),
            ("برنامه تاریخ‌های خاص قطار 525", "SelectedDates", "تأیید شده"),
            ("برنامه رفت و برگشت تهران مشهد", "RoundTrip", "فعال"),
            ("برنامه فوق‌العاده", "Extra", "پیشنهادی")
        };

        var programs = new List<MovementProgram>();
        for (var i = 0; i < specs.Length; i++)
        {
            var (title, type, status) = specs[i];
            var contractor = contractors.FirstOrDefault(x => x.Title == "نورالرضا") ?? contractors[0];
            var program = new MovementProgram
            {
                Title = title,
                ProgramType = type,
                StartDate = PersianDateHelper.FromPersianDate($"1404/{i + 1:D2}/01"),
                EndDate = PersianDateHelper.FromPersianDate($"1404/{i + 1:D2}/10"),
                SingleDate = PersianDateHelper.FromPersianDate($"1404/{i + 1:D2}/05"),
                IntervalDays = type == "EveryNDays" ? 3 : null,
                SelectedWeekDays = type == "SpecificWeekDays" ? "Saturday,Monday,Wednesday" : null,
                OperatorContractorId = contractor.Id,
                OperatorContractorSnapshot = contractor.Title,
                ProgramStatus = status,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = SampleCreatedBy,
                Description = SampleDescription
            };

            programs.Add(program);
            _context.MovementPrograms.Add(program);
        }

        await _context.SaveChangesAsync();

        foreach (var program in programs)
        {
            var route = routes[programs.IndexOf(program) % routes.Count];
            var wagon = wagons[programs.IndexOf(program) % wagons.Count];
            var leg1 = new MovementProgramLeg
            {
                MovementProgramId = program.Id,
                SequenceNo = 1,
                TrainNumber = program.ProgramType == "RoundTrip" ? "366" : "366",
                RouteId = route.Id,
                RouteCode = route.RouteCode,
                FromStationId = route.FromStationId,
                ToStationId = route.ToStationId,
                FromStationSnapshot = route.FromStation?.Title ?? string.Empty,
                ToStationSnapshot = route.ToStation?.Title ?? string.Empty,
                DistanceKm = route.DistanceKm,
                DepartureDayOffset = 0,
                DepartureTime = TimeSpan.FromHours(8),
                ArrivalDayOffset = route.DistanceKm > 700 ? 1 : 0,
                ArrivalTime = TimeSpan.FromHours(7),
                MovementStatusType = "فعال"
            };
            _context.MovementProgramLegs.Add(leg1);

            if (program.ProgramType == "RoundTrip")
            {
                var returnRoute = routes.FirstOrDefault(x =>
                    x.FromStationId == route.ToStationId &&
                    x.ToStationId == route.FromStationId) ?? route;
                _context.MovementProgramLegs.Add(new MovementProgramLeg
                {
                    MovementProgramId = program.Id,
                    SequenceNo = 2,
                    TrainNumber = "367",
                    RouteId = returnRoute.Id,
                    RouteCode = returnRoute.RouteCode,
                    FromStationId = returnRoute.FromStationId,
                    ToStationId = returnRoute.ToStationId,
                    FromStationSnapshot = returnRoute.FromStation?.Title ?? route.ToStation?.Title ?? string.Empty,
                    ToStationSnapshot = returnRoute.ToStation?.Title ?? route.FromStation?.Title ?? string.Empty,
                    DistanceKm = returnRoute.DistanceKm,
                    DepartureDayOffset = 1,
                    DepartureTime = TimeSpan.FromHours(9),
                    ArrivalDayOffset = 2,
                    ArrivalTime = TimeSpan.FromHours(8),
                    MovementStatusType = "فعال"
                });
            }

            _context.MovementProgramWagons.Add(new MovementProgramWagon
            {
                MovementProgramId = program.Id,
                WagonId = wagon.Id,
                WagonNumberSnapshot = wagon.WagonNumber,
                WagonTypeSnapshot = wagon.WagonType?.Title,
                ActiveFromDate = program.StartDate,
                ActiveToDate = program.EndDate,
                IsActive = true
            });

            _context.MovementProgramDates.Add(new MovementProgramDate
            {
                MovementProgramId = program.Id,
                DateValue = program.SingleDate ?? program.StartDate ?? PersianDateHelper.FromPersianDate("1404/01/01"),
                DateType = "Selected",
                CreatedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
        return programs;
    }

    private async Task CreateMovementPlansAsync(List<MovementProgram> programs, List<Route> routes, List<Wagon> wagons, List<Contractor> contractors)
    {
        var statuses = new[] { "پیشنهادی", "تأیید شده", "لغو شده", "دارای مغایرت", "تبدیل شده به رویداد" };
        var plans = new List<MovementPlan>();
        for (var i = 0; i < 80; i++)
        {
            var route = routes[i % routes.Count];
            var wagon = wagons[i % wagons.Count];
            var contractor = contractors[i % contractors.Count];
            var planDate = PersianDateHelper.FromPersianDate($"1404/{(i % 12) + 1:D2}/{(i % 25) + 1:D2}");
            var status = statuses[i % statuses.Length];
            plans.Add(new MovementPlan
            {
                MovementProgramId = programs[i % programs.Count].Id,
                PlanDate = planDate,
                BaseDate = planDate,
                WagonId = wagon.Id,
                WagonNumberSnapshot = wagon.WagonNumber,
                WagonTypeSnapshot = wagon.WagonType?.Title,
                TrainNumber = i % 2 == 0 ? "366" : "367",
                RouteId = route.Id,
                RouteCode = route.RouteCode,
                FromStationId = route.FromStationId,
                ToStationId = route.ToStationId,
                FromStationSnapshot = route.FromStation?.Title ?? string.Empty,
                ToStationSnapshot = route.ToStation?.Title ?? string.Empty,
                DistanceKm = route.DistanceKm,
                DepartureDate = planDate,
                DepartureTime = TimeSpan.FromHours(8 + (i % 8)),
                ArrivalDate = route.DistanceKm > 700 ? planDate.AddDays(1) : planDate,
                ArrivalTime = TimeSpan.FromHours(18),
                ContractorId = contractor.Id,
                ContractorSnapshot = contractor.Title,
                MovementStatusType = i % 7 == 0 ? "اجاره" : "فعال",
                AllocationType = i % 9 == 0 ? "رزرو" : i % 11 == 0 ? "جایگزین" : "اصلی",
                PlanStatus = status,
                IsConfirmed = status is "تأیید شده" or "تبدیل شده به رویداد",
                IsConvertedToEvent = status == "تبدیل شده به رویداد",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = SampleCreatedBy,
                Description = SampleDescription
            });
        }

        _context.MovementPlans.AddRange(plans);
        await _context.SaveChangesAsync();
    }

    private async Task CreateFleetAllocationsAsync(List<Wagon> wagons)
    {
        var allocations = new List<FleetAllocation>();
        for (var i = 0; i < 18; i++)
        {
            var wagon = wagons[i % wagons.Count];
            var type = i % 6 == 0 ? "جایگزین" : i % 4 == 0 ? "رزرو" : "اصلی";
            allocations.Add(new FleetAllocation
            {
                WagonId = wagon.Id,
                WagonNumberSnapshot = wagon.WagonNumber,
                WagonTypeSnapshot = wagon.WagonType?.Title,
                AllocationType = type,
                AllocationStatus = type == "رزرو" ? "رزرو" : type == "جایگزین" ? "جایگزین" : "تأیید شده",
                IsReserve = type == "رزرو",
                IsReplacement = type == "جایگزین",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = SampleCreatedBy,
                Description = SampleDescription
            });
        }

        _context.FleetAllocations.AddRange(allocations);
        await _context.SaveChangesAsync();
    }

    private async Task CreateRentalPlansAsync(List<Wagon> wagons, List<Route> routes, List<Contractor> contractors, List<RentalType> rentalTypes)
    {
        var noor = contractors.FirstOrDefault(x => x.Title == "نورالرضا") ?? contractors[0];
        var external = contractors.Where(x => x.Id != noor.Id).ToList();
        var rentals = new List<WagonRentalPlan>();

        for (var i = 0; i < 10; i++)
        {
            var direction = i < 5 ? "In" : "Out";
            var wagon = wagons[(i + 3) % wagons.Count];
            var route = routes[i % routes.Count];
            var rentalType = rentalTypes.Where(x => x.Direction == direction).ElementAt(i % rentalTypes.Count(x => x.Direction == direction));
            var otherCompany = external[i % external.Count];
            rentals.Add(new WagonRentalPlan
            {
                RentalDirection = direction,
                RentalTypeId = rentalType.Id,
                RentalTypeSnapshot = rentalType.Title,
                WagonId = wagon.Id,
                WagonNumberSnapshot = wagon.WagonNumber,
                WagonTypeSnapshot = wagon.WagonType?.Title,
                OwnerCompanyId = direction == "In" ? otherCompany.Id : noor.Id,
                OwnerCompanySnapshot = direction == "In" ? otherCompany.Title : noor.Title,
                RenterCompanyId = direction == "In" ? noor.Id : otherCompany.Id,
                RenterCompanySnapshot = direction == "In" ? noor.Title : otherCompany.Title,
                StartDate = PersianDateHelper.FromPersianDate($"1404/{(i % 10) + 1:D2}/05"),
                EndDate = PersianDateHelper.FromPersianDate($"1404/{(i % 10) + 1:D2}/20"),
                RouteId = route.Id,
                RouteCode = route.RouteCode,
                FromStationId = route.FromStationId,
                ToStationId = route.ToStationId,
                FromStationSnapshot = route.FromStation?.Title,
                ToStationSnapshot = route.ToStation?.Title,
                DistanceKm = route.DistanceKm,
                TrainNumber = i % 2 == 0 ? "366" : "524",
                RentalStatus = i % 3 == 0 ? "در حال اجرا" : "تأیید شده",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = SampleCreatedBy,
                Description = SampleDescription
            });
        }

        _context.WagonRentalPlans.AddRange(rentals);
        await _context.SaveChangesAsync();
    }

    private async Task CreateMaintenancePlansAsync(List<Wagon> wagons, List<Contractor> contractors, List<ExactLocation> exactLocations)
    {
        var plans = new List<WagonMaintenancePlan>();
        for (var i = 0; i < 15; i++)
        {
            var wagon = wagons[(i + 8) % wagons.Count];
            var contractor = contractors[i % contractors.Count];
            var location = exactLocations[i % exactLocations.Count];
            var startDate = PersianDateHelper.FromPersianDate($"1404/{(i % 12) + 1:D2}/{(i % 18) + 1:D2}");
            plans.Add(new WagonMaintenancePlan
            {
                WagonId = wagon.Id,
                WagonNumberSnapshot = wagon.WagonNumber,
                WagonTypeSnapshot = wagon.WagonType?.Title,
                MaintenanceType = i % 2 == 0 ? "برنامه‌ای" : "غیر برنامه‌ای",
                StatusSub1 = i % 3 == 0 ? "غیر فنی" : "فنی",
                StatusSub2 = i % 2 == 0 ? "برنامه‌ای" : "غیر برنامه‌ای",
                StatusSub3 = i % 3 == 0 ? "ذخیره" : "ترمز",
                StartDate = startDate,
                EndDate = startDate.AddDays(2 + (i % 4)),
                Location1 = "تهران",
                Location2 = "محوطه",
                Location3 = location.Title,
                ContractorId = contractor.Id,
                ContractorSnapshot = contractor.Title,
                MaintenanceStatus = i % 4 == 0 ? "در حال انجام" : "برنامه‌ریزی‌شده",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = SampleCreatedBy,
                Description = SampleDescription
            });
        }

        _context.WagonMaintenancePlans.AddRange(plans);
        await _context.SaveChangesAsync();
    }

    private async Task CreateDetachmentsAsync(List<Wagon> wagons)
    {
        var reasons = new[] { "توقف فنی", "توقف غیر فنی", "انفصال برنامه‌ای", "انفصال غیر برنامه‌ای", "جایگزینی واگن", "لغو سیر", "اجاره", "دستور راه‌آهن", "سانحه" };
        var detachments = new List<WagonDetachment>();
        for (var i = 0; i < 10; i++)
        {
            var wagon = wagons[(i + 12) % wagons.Count];
            var replacement = i % 2 == 0 ? wagons[(i + 13) % wagons.Count] : null;
            detachments.Add(new WagonDetachment
            {
                WagonId = wagon.Id,
                WagonNumberSnapshot = wagon.WagonNumber,
                DetachDate = PersianDateHelper.FromPersianDate($"1404/{(i % 10) + 1:D2}/{(i % 20) + 1:D2}"),
                DetachStationSnapshot = "تهران",
                DetachLocation = "ایستگاه",
                DetachReason = reasons[i % reasons.Length],
                IsPlanned = i % 2 == 0,
                ReplacementWagonId = replacement?.Id,
                ReplacementWagonNumberSnapshot = replacement?.WagonNumber,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = SampleCreatedBy,
                Description = SampleDescription
            });
        }

        _context.WagonDetachments.AddRange(detachments);
        await _context.SaveChangesAsync();
    }

    private static WagonEvent CreateRouteEvent(DateTime date, Wagon wagon, Contractor contractor, CompanyRole role, ExactLocation exact, Route route, (StatusLevel1 Level1, StatusLevel2 Level2, StatusLevel3 Level3) status, string mainStatus) => new()
    {
        EventDate = date,
        WagonId = wagon.Id,
        WagonNumber = wagon.WagonNumber,
        WagonTypeId = wagon.WagonTypeId,
        WagonType = wagon.WagonType?.Title,
        Status = mainStatus,
        StatusLevel1Id = status.Level1.Id,
        StatusSub1 = status.Level1.Title,
        StatusLevel2Id = status.Level2.Id,
        StatusSub2 = status.Level2.Title,
        StatusLevel3Id = status.Level3.Id,
        StatusSub3 = status.Level3.Title,
        Location1 = route.FromStation?.Title,
        Location2 = "ایستگاه",
        ExactLocationId = exact.Id,
        Location3 = exact.Title,
        RouteId = route.Id,
        RouteCode = route.RouteCode,
        FromStationId = route.FromStationId,
        FromStation = route.FromStation?.Title,
        ToStationId = route.ToStationId,
        ToStation = route.ToStation?.Title,
        DistanceKm = route.DistanceKm,
        ContractorId = contractor.Id,
        CompanyContractor = contractor.Title,
        CompanyRoleId = role.Id,
        CompanyContractorRole = role.Title,
        CreatedBy = SampleCreatedBy,
        CreatedAt = DateTime.UtcNow,
        Description = SampleDescription
    };

    private static WagonEvent CreateStopEvent(DateTime date, Wagon wagon, Contractor contractor, CompanyRole role, ExactLocation exact, (StatusLevel1 Level1, StatusLevel2 Level2, StatusLevel3 Level3) status) => new()
    {
        EventDate = date,
        WagonId = wagon.Id,
        WagonNumber = wagon.WagonNumber,
        WagonTypeId = wagon.WagonTypeId,
        WagonType = wagon.WagonType?.Title,
        Status = "Stop",
        StatusLevel1Id = status.Level1.Id,
        StatusSub1 = status.Level1.Title,
        StatusLevel2Id = status.Level2.Id,
        StatusSub2 = status.Level2.Title,
        StatusLevel3Id = status.Level3.Id,
        StatusSub3 = status.Level3.Title,
        Location1 = "تهران",
        Location2 = "محوطه",
        ExactLocationId = exact.Id,
        Location3 = exact.Title,
        RouteCode = null,
        FromStation = null,
        ToStation = null,
        DistanceKm = 0,
        ContractorId = contractor.Id,
        CompanyContractor = contractor.Title,
        CompanyRoleId = role.Id,
        CompanyContractorRole = role.Title,
        CreatedBy = SampleCreatedBy,
        CreatedAt = DateTime.UtcNow,
        Description = SampleDescription
    };
}
