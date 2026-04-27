using Arithmetic.Domain;

namespace Arithmetic.Application;

public interface ICalculator
{
    /// <summary>
    /// 문자열 식을 파싱한 뒤 연산을 수행합니다.
    /// </summary>
    OperationResult Calculate(string expression);
}
