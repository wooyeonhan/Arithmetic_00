using Arithmetic.Domain;

namespace Arithmetic.Parsing;

public interface IExpressionParser
{
    /// <summary>
    /// "left op right" 형태(공백으로 구분)의 식을 파싱합니다. 예: "12 + 3".
    /// </summary>
    ExpressionParseResult Parse(string input);
}
