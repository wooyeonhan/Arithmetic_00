namespace Arithmetic.Domain;

/// <summary>
/// 순수 사칙연산 함수. UI·파싱과 무관한 도메인 계산만 담당합니다.
/// </summary>
public static class ArithmeticFunctions
{
    public static double Add(double left, double right) => left + right;

    public static double Subtract(double left, double right) => left - right;

    public static double Multiply(double left, double right) => left * right;

    /// <summary>
    /// 나눗셈. 나누는 수가 0이면 <see cref="DivideByZeroException"/>을 던집니다.
    /// </summary>
    /// <exception cref="DivideByZeroException">right가 0일 때</exception>
    public static double Divide(double left, double right)
    {
        if (right == 0.0)
            throw new DivideByZeroException("Divisor cannot be zero.");

        return left / right;
    }
}
