namespace Arithmetic.Domain.Operations;

public interface IOperation
{
    OperationResult Execute(double left, double right);
}
