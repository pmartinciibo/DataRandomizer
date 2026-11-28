using DataRandomizer.Cli;
using DataRandomizer.Data;

namespace DataRandomizer.Tests.Cli;

public class ConsoleAppTests
{
    private readonly ConsoleApp _app = new(new RandomDataService(new Random(1)));
    private readonly StringWriter _output = new();
    private readonly StringWriter _error = new();

    private string[] OutputLines =>
        _output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void Run_ValidArguments_WritesOneValuePerLineAndReturnsZero()
    {
        int exitCode = _app.Run(["State", "4"], _output, _error);

        Assert.Equal(ConsoleApp.ExitSuccess, exitCode);
        Assert.Equal(4, OutputLines.Length);
        Assert.All(OutputLines, line => Assert.Contains(line, DataLists.States));
        Assert.Equal(string.Empty, _error.ToString());
    }

    [Fact]
    public void Run_ValuesContainingSpaces_StayOnOneLine()
    {
        // "New Hampshire", "North Carolina", etc. must not be split.
        _app.Run(["State", "200"], _output, _error);

        Assert.Equal(200, OutputLines.Length);
    }

    [Fact]
    public void Run_InvalidArguments_WritesErrorAndUsageToErrorStream()
    {
        int exitCode = _app.Run(["Planet", "3"], _output, _error);

        Assert.Equal(ConsoleApp.ExitInvalidArguments, exitCode);
        Assert.Equal(string.Empty, _output.ToString());
        Assert.Contains("Error: Unknown data type 'Planet'", _error.ToString());
        Assert.Contains("Usage: DataRandomizer <DataType> <Count>", _error.ToString());
    }

    [Fact]
    public void Run_NoArguments_ReturnsInvalidArguments()
    {
        int exitCode = _app.Run([], _output, _error);

        Assert.Equal(ConsoleApp.ExitInvalidArguments, exitCode);
        Assert.Contains("Usage:", _error.ToString());
    }

    [Fact]
    public void UsageText_ListsEveryDataType()
    {
        foreach (var name in Enum.GetNames<DataType>())
        {
            Assert.Contains(name, ConsoleApp.UsageText);
        }
    }

    [Fact]
    public void Constructor_WithNullService_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ConsoleApp(null!));
    }
}
