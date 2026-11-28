using System.Text.RegularExpressions;
using DataRandomizer.Generators;

namespace DataRandomizer.Tests.Generators;

public partial class PhoneNumberGeneratorTests
{
    [GeneratedRegex(@"^\((?<area>[2-9]\d{2})\) (?<exchange>[2-9]\d{2})-(?<line>\d{4})$")]
    private static partial Regex PhonePattern();

    [Fact]
    public void DataType_IsPhoneNumber()
    {
        Assert.Equal(DataType.PhoneNumber, new PhoneNumberGenerator(new Random(1)).DataType);
    }

    [Fact]
    public void Generate_ReturnsNanpFormattedNumber()
    {
        var generator = new PhoneNumberGenerator(new Random(11));

        for (int i = 0; i < 2000; i++)
        {
            Assert.Matches(PhonePattern(), generator.Generate());
        }
    }

    [Fact]
    public void Generate_NeverUsesN11ServiceCodes()
    {
        var generator = new PhoneNumberGenerator(new Random(5));

        for (int i = 0; i < 5000; i++)
        {
            var match = PhonePattern().Match(generator.Generate());
            Assert.True(match.Success);
            Assert.False(match.Groups["area"].Value.EndsWith("11"), $"Area code {match.Groups["area"].Value} is an N11 code.");
            Assert.False(match.Groups["exchange"].Value.EndsWith("11"), $"Exchange {match.Groups["exchange"].Value} is an N11 code.");
        }
    }

    [Fact]
    public void Generate_SkipsN11CodeAndRetries()
    {
        // The first two draws are N11 codes (911, 411) and must be rejected.
        var random = new SequenceRandom(911, 212, 411, 555, 1234);
        var generator = new PhoneNumberGenerator(random);

        Assert.Equal("(212) 555-1234", generator.Generate());
    }

    [Fact]
    public void Generate_PadsLineNumberWithLeadingZeros()
    {
        var generator = new PhoneNumberGenerator(new SequenceRandom(303, 555, 7));

        Assert.Equal("(303) 555-0007", generator.Generate());
    }

    [Fact]
    public void Constructor_WithNullRandom_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new PhoneNumberGenerator(null!));
    }

    /// <summary>Returns a fixed sequence of values from Next(min, max).</summary>
    private sealed class SequenceRandom(params int[] values) : Random
    {
        private int _index;

        public override int Next(int minValue, int maxValue) => values[_index++];
    }
}
