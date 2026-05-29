using WagonEvents.Core.Common;

namespace WagonEvents.Data.Services;

public interface ISampleDataService
{
    Task<bool> HasSampleData1404Async();

    Task<OperationResult> CreateSampleData1404Async(string? createdBy);
}
