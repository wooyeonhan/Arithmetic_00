namespace Arithmetic.Domain.Operations;

public sealed class DivisionOperation : IOperation
{
    public OperationResult Execute(double left, double right)
    {
        try
        {
            return OperationResult.Ok(ArithmeticFunctions.Divide(left, right));
        }
        catch (DivideByZeroException ex)
        {
            return OperationResult.Fail(ex.Message);
        }
    }
}
