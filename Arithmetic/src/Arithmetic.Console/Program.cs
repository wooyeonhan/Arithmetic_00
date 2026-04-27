using System.Globalization;
using Arithmetic.Application;
using Arithmetic.Cli;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddArithmetic();
var provider = services.BuildServiceProvider();

var input = provider.GetRequiredService<IInputReader>();
var output = provider.GetRequiredService<IOutputWriter>();
var calculator = provider.GetRequiredService<ICalculator>();

output.WriteLine("Arithmetic — enter expressions like: 12 + 3");
output.WriteLine("Operators: +  -  *  /   (use spaces between tokens)");
output.WriteLine("Empty line exits.");
output.WriteLine("");

while (true)
{
    output.WriteLine("Input:");
    var line = input.ReadLine();
    if (string.IsNullOrWhiteSpace(line))
        break;

    var result = calculator.Calculate(line);

    output.WriteLine("Output:");
    if (result.IsSuccess)
    {
        output.WriteLine($"  Result = {result.Value.ToString(CultureInfo.InvariantCulture)}");
    }
    else
    {
        output.WriteLine($"  Error: {result.ErrorMessage}");
    }

    output.WriteLine("");
}

output.WriteLine("Goodbye.");
