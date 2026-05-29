namespace WagonEvents.Core.Common;

/// <summary>
/// نتیجه اعتبارسنجی
/// </summary>
public class ValidationResult
{
    public bool IsValid { get; private set; }
    public IReadOnlyList<string> Errors { get; private set; }

    private ValidationResult(bool isValid, IReadOnlyList<string> errors)
    {
        IsValid = isValid;
        Errors = errors;
    }

    public static ValidationResult Success() =>
        new(true, Array.Empty<string>());

    public static ValidationResult Failure(IEnumerable<string> errors) =>
        new(false, errors.ToList().AsReadOnly());

    public string ErrorMessage => string.Join(Environment.NewLine, Errors);
}
