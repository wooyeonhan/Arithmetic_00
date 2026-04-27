using Arithmetic.Domain.Operations;
using Xunit;

namespace Arithmetic.Domain.Tests;

public class DivisionOperationTests
{
    private readonly DivisionOperation _sut = new();

    [Fact]
    public void Execute_returns_success_for_valid_division()
    {
        var result = _sut.Execute(8, 2);
        Assert.True(result.IsSuccess);
        Assert.Equal(4, result.Value);
    }

    [Fact]
    public void Execute_returns_failure_instead_of_throwing_on_divide_by_zero()
    {
        var result = _sut.Execute(5, 0);
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
    }
}
