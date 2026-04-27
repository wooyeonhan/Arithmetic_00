using System.Globalization;
using Arithmetic.Domain;

namespace Arithmetic.Parsing;

public sealed class SimpleExpressionParser : IExpressionParser
{
    public ExpressionParseResult Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return ExpressionParseResult.Fail("Input is empty.");

        var parts = input.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3)
            return ExpressionParseResult.Fail(
                "Expected three tokens: <left> <operator> <right> (e.g. \"12 + 3\").");

        if (!double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var left))
            return ExpressionParseResult.Fail($"Invalid left operand: \"{parts[0]}\".");

        if (!double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var right))
            return ExpressionParseResult.Fail($"Invalid right operand: \"{parts[2]}\".");

        var opToken = parts[1];
        var op = opToken switch
        {
            "+" => OperatorKind.Add,
            "-" => OperatorKind.Subtract,
            "*" => OperatorKind.Multiply,
            "/" => OperatorKind.Divide,
            _ => (OperatorKind?)null,
        };

        if (op is null)
            return ExpressionParseResult.Fail($"Unknown operator: \"{opToken}\". Use + - * /.");

        return ExpressionParseResult.Ok(left, right, op.Value);
    }
}
