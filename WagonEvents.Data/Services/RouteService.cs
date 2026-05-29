using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Common;
using WagonEvents.Core.DTOs;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Services;

public class RouteService : IRouteService
{
    private readonly AppDbContext _context;

    public RouteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RouteLookupDto?> GetByRouteCodeAsync(int routeCode) =>
        await _context.Routes.AsNoTracking()
            .Include(x => x.FromStation)
            .Include(x => x.ToStation)
            .Where(x => x.RouteCode == routeCode && x.IsActive)
            .Select(x => new RouteLookupDto
            {
                Id = x.Id,
                Title = x.RouteCode.ToString(),
                RouteCode = x.RouteCode,
                FromStationId = x.FromStationId,
                FromStationTitle = x.FromStation!.Title,
                ToStationId = x.ToStationId,
                ToStationTitle = x.ToStation!.Title,
                DistanceKm = x.DistanceKm,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

    public async Task<OperationResult> ValidateRouteAsync(int routeCode, int fromStationId, int toStationId, int distanceKm, int? routeId = null)
    {
        if (fromStationId == toStationId)
            return OperationResult.Failure("مبدأ و مقصد نمی‌توانند یکسان باشند.");

        if (distanceKm <= 0)
            return OperationResult.Failure("مسافت کیلومتر باید بزرگتر از صفر باشد.");

        var duplicate = await _context.Routes.AnyAsync(x => x.RouteCode == routeCode && (!routeId.HasValue || x.Id != routeId.Value));
        if (duplicate)
            return OperationResult.Failure("این مقدار قبلاً ثبت شده است.");

        return OperationResult.Success();
    }
}
