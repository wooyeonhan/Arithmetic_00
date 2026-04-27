namespace Arithmetic.Domain.Operations;

public sealed class AdditionOperation : IOperation
{
    public OperationResult Execute(double left, double right) =>
        OperationResult.Ok(ArithmeticFunctions.Add(left, right));
}
