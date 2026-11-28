namespace DataRandomizer.Cli;

/// <summary>
/// The parsed form of the command line, or the reason it could not be parsed.
/// </summary>
public sealed record ParseResult(bool IsSuccess, DataType DataType, int Count, string? Error)
{
    public static ParseResult Success(DataType dataType, int count) => new(true, dataType, count, null);

    public static ParseResult Failure(string error) => new(false, default, 0, error);
}

/// <summary>
/// Parses the command line form "&lt;DataType&gt; &lt;Count&gt;".
/// </summary>
public static class ArgumentParser
{
    /// <summary>The largest count accepted, to avoid runaway memory use.</summary>
    public const int MaxCount = 1_000_000;

    public static ParseResult Parse(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

        if (args.Length != 2)
        {
            return ParseResult.Failure($"Expected 2 arguments but received {args.Length}.");
        }

        string typeText = args[0].Trim();
        string countText = args[1].Trim();

        // Enum.TryParse also accepts numbers ("1") and comma lists ("City,State"), so only
        // accept text that matches a defined name exactly (ignoring case).
        var dataType = Enum.GetValues<DataType>()
            .Cast<DataType?>()
            .FirstOrDefault(t => string.Equals(t.ToString(), typeText, StringComparison.OrdinalIgnoreCase));

        if (dataType is null)
        {
            return ParseResult.Failure(
                $"Unknown data type '{args[0]}'. Valid types: {string.Join(", ", Enum.GetNames<DataType>())}.");
        }

        if (!int.TryParse(countText, out int count) || count < 1 || count > MaxCount)
        {
            return ParseResult.Failure(
                $"Count must be a whole number from 1 to {MaxCount:N0}; received '{args[1]}'.");
        }

        return ParseResult.Success(dataType.Value, count);
    }
}
