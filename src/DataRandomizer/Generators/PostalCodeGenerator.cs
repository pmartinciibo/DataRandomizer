namespace DataRandomizer.Generators;

/// <summary>
/// Generates 5-digit US ZIP codes in the range 00501-99950 (the lowest and highest ZIP codes in use).
/// </summary>
public class PostalCodeGenerator : IDataGenerator
{
    public const int MinZip = 501;
    public const int MaxZip = 99950;

    private readonly Random _random;

    public PostalCodeGenerator(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        _random = random;
    }

    public DataType DataType => DataType.PostalCode;

    public string Generate() => _random.Next(MinZip, MaxZip + 1).ToString("D5");
}
