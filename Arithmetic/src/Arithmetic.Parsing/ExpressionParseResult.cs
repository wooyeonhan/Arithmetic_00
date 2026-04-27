using Arithmetic.Domain;

namespace Arithmetic.Parsing;

public readonly struct ExpressionParseResult
{
    public bool IsSuccess { get; init; }
    public double Left { get; init; }
    public double Right { get; init; }
    public OperatorKind Operator { get; init; }
    public string? ErrorMessage { get; init; }

    public static ExpressionParseResult Ok(double left, double right, OperatorKind op) =>
        new() { IsSuccess = true, Left = left, Right = right, Operator = op };

    public static ExpressionParseResult Fail(string message) =>
        new() { IsSuccess = false, ErrorMessage = message };
}
