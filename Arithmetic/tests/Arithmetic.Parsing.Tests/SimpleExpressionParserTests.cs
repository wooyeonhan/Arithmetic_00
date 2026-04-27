using Arithmetic.Domain;
using Arithmetic.Parsing;
using Xunit;

namespace Arithmetic.Parsing.Tests;

public class SimpleExpressionParserTests
{
    private readonly SimpleExpressionParser _sut = new();

    [Theory]
    [InlineData("12 + 3", 12, 3, OperatorKind.Add)]
    [InlineData("  5  *  2  ", 5, 2, OperatorKind.Multiply)]
    [InlineData("10 / 4", 10, 4, OperatorKind.Divide)]
    [InlineData("7 - 1", 7, 1, OperatorKind.Subtract)]
    public void Parse_success_for_well_formed_input(
        string input,
        double left,
        double right,
        OperatorKind op)
    {
        var r = _sut.Parse(input);
        Assert.True(r.IsSuccess);
        Assert.Equal(left, r.Left);
        Assert.Equal(right, r.Right);
        Assert.Equal(op, r.Operator);
    }

    [Fact]
    public void Parse_fails_on_empty_input()
    {
        var r = _sut.Parse("   ");
        Assert.False(r.IsSuccess);
    }

    [Fact]
    public void Parse_fails_on_unknown_operator()
    {
        var r = _sut.Parse("1 ^ 2");
        Assert.False(r.IsSuccess);
    }
}
