namespace Arithmetic.Domain;

public readonly struct OperationResult
{
    public bool IsSuccess { get; init; }
    public double Value { get; init; }
    public string? ErrorMessage { get; init; }

    public static OperationResult Ok(double value) =>
        new() { IsSuccess = true, Value = value };

    public static OperationResult Fail(string message) =>
        new() { IsSuccess = false, ErrorMessage = message };
}
