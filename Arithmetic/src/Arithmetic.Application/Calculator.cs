using Arithmetic.Domain;
using Arithmetic.Parsing;

namespace Arithmetic.Application;

public sealed class Calculator : ICalculator
{
    private readonly IExpressionParser _parser;
    private readonly IOperationResolver _resolver;

    public Calculator(IExpressionParser parser, IOperationResolver resolver)
    {
        _parser = parser;
        _resolver = resolver;
    }

    public OperationResult Calculate(string expression)
    {
        var parsed = _parser.Parse(expression);
        if (!parsed.IsSuccess)
            return OperationResult.Fail(parsed.ErrorMessage ?? "Parse error.");

        var operation = _resolver.Resolve(parsed.Operator);
        return operation.Execute(parsed.Left, parsed.Right);
    }
}
