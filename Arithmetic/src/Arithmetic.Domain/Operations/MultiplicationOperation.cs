namespace Arithmetic.Domain.Operations;

public sealed class MultiplicationOperation : IOperation
{
    public OperationResult Execute(double left, double right) =>
        OperationResult.Ok(ArithmeticFunctions.Multiply(left, right));
}
