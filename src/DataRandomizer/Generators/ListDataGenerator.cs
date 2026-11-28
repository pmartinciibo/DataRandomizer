namespace DataRandomizer.Generators;

/// <summary>
/// Generates values by picking a random entry from a fixed list.
/// </summary>
public class ListDataGenerator : IDataGenerator
{
    private readonly IReadOnlyList<string> _values;
    private readonly Random _random;

    public ListDataGenerator(DataType dataType, IReadOnlyList<string> values, Random random)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(random);
        if (values.Count == 0)
        {
            throw new ArgumentException("The value list must contain at least one entry.", nameof(values));
        }

        DataType = dataType;
        _values = values;
        _random = random;
    }

    public DataType DataType { get; }

    public string Generate() => _values[_random.Next(_values.Count)];
}
