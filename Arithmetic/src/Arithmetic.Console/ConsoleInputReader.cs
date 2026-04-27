namespace Arithmetic.Cli;

public sealed class ConsoleInputReader : IInputReader
{
    public string? ReadLine() => global::System.Console.ReadLine();
}
