using WagonEvents.Core.DTOs;

namespace WagonEvents.Data.Services;

public interface IWagonAvailabilityService
{
    Task<WagonAvailabilityDto> GetAvailabilityAsync(int wagonId, DateTime date, DateTime? startDateTime = null, DateTime? endDateTime = null);

    Task<IReadOnlyList<WagonAvailabilityDto>> GetAllAvailabilityAsync(DateTime date);
}
