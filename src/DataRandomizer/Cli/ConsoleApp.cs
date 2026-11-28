namespace DataRandomizer.Cli;

/// <summary>
/// Runs the command line workflow against injectable writers so it can be tested.
/// </summary>
public class ConsoleApp
{
    public const int ExitSuccess = 0;
    public const int ExitInvalidArguments = 1;

    private readonly RandomDataService _service;

    public ConsoleApp(RandomDataService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        _service = service;
    }

    public static string UsageText =>
        $"""
        Usage: DataRandomizer <DataType> <Count>

          DataType  One of: {string.Join(", ", Enum.GetNames<DataType>())} (case-insensitive)
          Count     Number of values to return (1 to {ArgumentParser.MaxCount:N0})

        Example: DataRandomizer City 10
        """;

    public int Run(string[] args, TextWriter output, TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        var parsed = ArgumentParser.Parse(args);
        if (!parsed.IsSuccess)
        {
            error.WriteLine($"Error: {parsed.Error}");
            error.WriteLine();
            error.WriteLine(UsageText);
            return ExitInvalidArguments;
        }

        foreach (var value in _service.Generate(parsed.DataType, parsed.Count))
        {
            output.WriteLine(value);
        }

        return ExitSuccess;
    }
}
