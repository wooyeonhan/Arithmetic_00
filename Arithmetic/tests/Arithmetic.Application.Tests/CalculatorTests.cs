using Arithmetic.Application;
using Arithmetic.Domain.Operations;
using Arithmetic.Parsing;
using Xunit;

namespace Arithmetic.Application.Tests;

public class CalculatorTests
{
    private static Calculator CreateSut() =>
        new(
            new SimpleExpressionParser(),
            new OperationResolver(
                new AdditionOperation(),
                new SubtractionOperation(),
                new MultiplicationOperation(),
                new DivisionOperation()));

    [Fact]
    public void Calculate_parses_and_adds()
    {
        var sut = CreateSut();
        var r = sut.Calculate("10 + 2");
        Assert.True(r.IsSuccess);
        Assert.Equal(12, r.Value);
    }

    [Fact]
    public void Calculate_returns_parse_error_for_invalid_expression()
    {
        var sut = CreateSut();
        var r = sut.Calculate("only-one-token");
        Assert.False(r.IsSuccess);
        Assert.NotNull(r.ErrorMessage);
    }

    [Fact]
    public void Calculate_returns_domain_error_on_division_by_zero()
    {
        var sut = CreateSut();
        var r = sut.Calculate("9 / 0");
        Assert.False(r.IsSuccess);
        Assert.NotNull(r.ErrorMessage);
    }
}
