namespace Arithmetic.Cli;

public sealed class ConsoleOutputWriter : IOutputWriter
{
    public void WriteLine(string line) => global::System.Console.WriteLine(line);
}
