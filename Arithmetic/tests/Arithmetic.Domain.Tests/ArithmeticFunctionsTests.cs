using Arithmetic.Domain;
using Xunit;

namespace Arithmetic.Domain.Tests;

public class ArithmeticFunctionsTests
{
    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-1, 1, 0)]
    public void Add_returns_sum(double left, double right, double expected)
    {
        Assert.Equal(expected, ArithmeticFunctions.Add(left, right));
    }

    [Theory]
    [InlineData(5, 2, 3)]
    [InlineData(0, 7, -7)]
    public void Subtract_returns_difference(double left, double right, double expected)
    {
        Assert.Equal(expected, ArithmeticFunctions.Subtract(left, right));
    }

    [Theory]
    [InlineData(3, 4, 12)]
    [InlineData(-2, 5, -10)]
    public void Multiply_returns_product(double left, double right, double expected)
    {
        Assert.Equal(expected, ArithmeticFunctions.Multiply(left, right));
    }

    [Theory]
    [InlineData(10, 2, 5)]
    [InlineData(1, 4, 0.25)]
    public void Divide_returns_quotient_when_divisor_nonzero(double left, double right, double expected)
    {
        Assert.Equal(expected, ArithmeticFunctions.Divide(left, right));
    }

    [Fact]
    public void Divide_throws_DivideByZeroException_when_divisor_is_zero()
    {
        var ex = Assert.Throws<DivideByZeroException>(() => ArithmeticFunctions.Divide(1, 0));
        Assert.Contains("zero", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Divide_throws_when_divisor_is_negative_zero()
    {
        Assert.Throws<DivideByZeroException>(() => ArithmeticFunctions.Divide(1, -0.0));
    }
}
