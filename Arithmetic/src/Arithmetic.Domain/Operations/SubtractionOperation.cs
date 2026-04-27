namespace Arithmetic.Domain.Operations;

public sealed class SubtractionOperation : IOperation
{
    public OperationResult Execute(double left, double right) =>
        OperationResult.Ok(ArithmeticFunctions.Subtract(left, right));
}
