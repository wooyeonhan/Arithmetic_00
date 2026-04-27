using Arithmetic.Application;
using Arithmetic.Domain.Operations;
using Arithmetic.Parsing;
using Microsoft.Extensions.DependencyInjection;

namespace Arithmetic.Cli;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddArithmetic(this IServiceCollection services)
    {
        services.AddSingleton<IExpressionParser, SimpleExpressionParser>();
        services.AddSingleton<AdditionOperation>();
        services.AddSingleton<SubtractionOperation>();
        services.AddSingleton<MultiplicationOperation>();
        services.AddSingleton<DivisionOperation>();
        services.AddSingleton<IOperationResolver, OperationResolver>();
        services.AddSingleton<ICalculator, Calculator>();
        services.AddSingleton<IInputReader, ConsoleInputReader>();
        services.AddSingleton<IOutputWriter, ConsoleOutputWriter>();
        return services;
    }
}
