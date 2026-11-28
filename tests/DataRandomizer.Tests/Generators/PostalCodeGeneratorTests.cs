using System.Text.RegularExpressions;
using DataRandomizer.Generators;

namespace DataRandomizer.Tests.Generators;

public class PostalCodeGeneratorTests
{
    [Fact]
    public void DataType_IsPostalCode()
    {
        Assert.Equal(DataType.PostalCode, new PostalCodeGenerator(new Random(1)).DataType);
    }

    [Fact]
    public void Generate_ReturnsFiveDigitsWithinValidRange()
    {
        var generator = new PostalCodeGenerator(new Random(7));

        for (int i = 0; i < 2000; i++)
        {
            string zip = generator.Generate();

            Assert.Matches(new Regex(@"^\d{5}$"), zip);
            int numeric = int.Parse(zip);
            Assert.InRange(numeric, PostalCodeGenerator.MinZip, PostalCodeGenerator.MaxZip);
        }
    }

    [Fact]
    public void Generate_KeepsLeadingZeros()
    {
        // Random that always returns the minimum of the requested range.
        var generator = new PostalCodeGenerator(new MinValueRandom());

        Assert.Equal("00501", generator.Generate());
    }

    [Fact]
    public void Generate_WithSameSeed_ReturnsSameSequence()
    {
        var a = new PostalCodeGenerator(new Random(3));
        var b = new PostalCodeGenerator(new Random(3));

        Assert.Equal(
            Enumerable.Range(0, 20).Select(_ => a.Generate()),
            Enumerable.Range(0, 20).Select(_ => b.Generate()));
    }

    [Fact]
    public void Constructor_WithNullRandom_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new PostalCodeGenerator(null!));
    }

    private sealed class MinValueRandom : Random
    {
        public override int Next(int minValue, int maxValue) => minValue;
    }
}
