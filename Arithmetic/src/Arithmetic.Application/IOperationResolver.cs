using Arithmetic.Domain;
using Arithmetic.Domain.Operations;

namespace Arithmetic.Application;

public interface IOperationResolver
{
    IOperation Resolve(OperatorKind kind);
}
