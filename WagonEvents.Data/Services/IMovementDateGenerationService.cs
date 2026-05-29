using WagonEvents.Core.DTOs;

namespace WagonEvents.Data.Services;

public interface IMovementDateGenerationService
{
    IReadOnlyList<DateTime> GenerateDates(MovementDateGenerationRequestDto request);
}
