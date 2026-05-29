using Microsoft.EntityFrameworkCore;
using WagonEvents.Core.Models;
using WagonEvents.Data.DbContexts;

namespace WagonEvents.Data.Repositories;

/// <summary>
/// انبار جزئیات وضعیت
/// </summary>
public class StatusDetailRepository : IStatusDetailRepository
{
    private readonly AppDbContext _context;

    public StatusDetailRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StatusDetail>> GetAllAsync()
    {
        return await _context.StatusDetails.ToListAsync();
    }

    public async Task<IEnumerable<StatusDetail>> GetByStatusAsync(string status)
    {
        return await _context.StatusDetails
            .Where(sd => sd.Status == status)
            .ToListAsync();
    }

    public async Task<IEnumerable<StatusDetail>> GetByStatusAndMainIdAsync(string status, int mainId)
    {
        return await _context.StatusDetails
            .Where(sd => sd.Status == status && sd.MainId == mainId)
            .ToListAsync();
    }
}
