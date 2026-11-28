namespace DataRandomizer.Generators;

/// <summary>
/// Generates US phone numbers formatted as "(NXX) NXX-XXXX" that follow North American
/// Numbering Plan rules: the area code and exchange start with 2-9, and neither one is an
/// N11 service code (such as 411 or 911).
/// </summary>
public class PhoneNumberGenerator : IDataGenerator
{
    private readonly Random _random;

    public PhoneNumberGenerator(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        _random = random;
    }

    public DataType DataType => DataType.PhoneNumber;

    public string Generate()
    {
        int areaCode = NextNxx();
        int exchange = NextNxx();
        int line = _random.Next(0, 10000);
        return $"({areaCode:D3}) {exchange:D3}-{line:D4}";
    }

    /// <summary>
    /// Returns a 3-digit NXX code: first digit 2-9, other digits 0-9, never ending in "11".
    /// </summary>
    private int NextNxx()
    {
        while (true)
        {
            int value = _random.Next(200, 1000);
            if (value % 100 != 11)
            {
                return value;
            }
        }
    }
}
