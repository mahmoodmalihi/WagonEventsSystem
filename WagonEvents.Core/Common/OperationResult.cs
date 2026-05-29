namespace WagonEvents.Core.Common;

/// <summary>
/// نتیجه عملیات عمومی
/// </summary>
public class OperationResult
{
    public bool IsSuccess { get; private set; }
    public string? ErrorMessage { get; private set; }

    private OperationResult(bool isSuccess, string? errorMessage)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
    }

    public static OperationResult Success() => new(true, null);
    public static OperationResult Failure(string errorMessage) => new(false, errorMessage);
}

/// <summary>
/// نتیجه عملیات با داده بازگشتی
/// </summary>
public class OperationResult<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? ErrorMessage { get; private set; }

    private OperationResult(bool isSuccess, T? data, string? errorMessage)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorMessage = errorMessage;
    }

    public static OperationResult<T> Success(T data) => new(true, data, null);
    public static OperationResult<T> Failure(string errorMessage) => new(false, default, errorMessage);
}
