using Arithmetic.Domain;
using Arithmetic.Domain.Operations;

namespace Arithmetic.Application;

public sealed class OperationResolver : IOperationResolver
{
    private readonly IReadOnlyDictionary<OperatorKind, IOperation> _map;

    public OperationResolver(
        AdditionOperation add,
        SubtractionOperation subtract,
        MultiplicationOperation multiply,
        DivisionOperation divide)
    {
        _map = new Dictionary<OperatorKind, IOperation>
        {
            [OperatorKind.Add] = add,
            [OperatorKind.Subtract] = subtract,
            [OperatorKind.Multiply] = multiply,
            [OperatorKind.Divide] = divide,
        };
    }

    public IOperation Resolve(OperatorKind kind) => _map[kind];
}
