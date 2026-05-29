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

            await CreateEventsAsync(wagons, wagonTypes, roles, contractors, stations, routes, exactLocations, status);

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

    private Task<bool> HasPartialSampleDataAsync() =>
        _context.WagonEvents.AnyAsync(x =>
            x.CreatedBy == SampleCreatedBy &&
            x.Description != null &&
            x.Description.Contains(SampleDescription));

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
