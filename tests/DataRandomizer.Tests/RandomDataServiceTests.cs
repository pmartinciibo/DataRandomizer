using DataRandomizer.Data;
using DataRandomizer.Generators;

namespace DataRandomizer.Tests;

public class RandomDataServiceTests
{
    public static TheoryData<DataType> AllDataTypes => new(Enum.GetValues<DataType>());

    [Theory]
    [MemberData(nameof(AllDataTypes))]
    public void Generate_ReturnsRequestedNumberOfValues(DataType dataType)
    {
        var service = new RandomDataService(new Random(1));

        var values = service.Generate(dataType, 25);

        Assert.Equal(25, values.Count);
        Assert.All(values, v => Assert.False(string.IsNullOrWhiteSpace(v)));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(1000)]
    public void Generate_HandlesCountBoundaries(int count)
    {
        var service = new RandomDataService(new Random(1));

        Assert.Equal(count, service.Generate(DataType.City, count).Count);
    }

    [Theory]
    [InlineData(DataType.City)]
    [InlineData(DataType.State)]
    [InlineData(DataType.FirstName)]
    [InlineData(DataType.LastName)]
    public void Generate_ListTypes_ReturnValuesFromMatchingList(DataType dataType)
    {
        var expected = dataType switch
        {
            DataType.City => DataLists.Cities,
            DataType.State => DataLists.States,
            DataType.FirstName => DataLists.FirstNames,
            DataType.LastName => DataLists.LastNames,
            _ => throw new ArgumentOutOfRangeException(nameof(dataType)),
        };
        var service = new RandomDataService(new Random(1));

        Assert.All(service.Generate(dataType, 200), v => Assert.Contains(v, expected));
    }

    [Fact]
    public void Generate_PostalCode_ReturnsFiveDigitCodes()
    {
        var service = new RandomDataService(new Random(1));

        Assert.All(service.Generate(DataType.PostalCode, 100), v => Assert.Matches(@"^\d{5}$", v));
    }

    [Fact]
    public void Generate_PhoneNumber_ReturnsFormattedNumbers()
    {
        var service = new RandomDataService(new Random(1));

        Assert.All(service.Generate(DataType.PhoneNumber, 100),
            v => Assert.Matches(@"^\([2-9]\d{2}\) [2-9]\d{2}-\d{4}$", v));
    }

    [Fact]
    public void Generate_WithSameSeed_ReturnsSameValues()
    {
        var a = new RandomDataService(new Random(99)).Generate(DataType.FirstName, 50);
        var b = new RandomDataService(new Random(99)).Generate(DataType.FirstName, 50);

        Assert.Equal(a, b);
    }

    [Fact]
    public void Generate_WithDefaultConstructor_Works()
    {
        var service = new RandomDataService();

        Assert.Equal(5, service.Generate(DataType.State, 5).Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Generate_WithNonPositiveCount_Throws(int count)
    {
        var service = new RandomDataService(new Random(1));

        Assert.Throws<ArgumentOutOfRangeException>(() => service.Generate(DataType.City, count));
    }

    [Fact]
    public void Generate_ForUnregisteredType_ThrowsNotSupported()
    {
        var service = new RandomDataService([new PostalCodeGenerator(new Random(1))]);

        Assert.Throws<NotSupportedException>(() => service.Generate(DataType.City, 1));
    }

    [Fact]
    public void Generate_UsesSuppliedGenerator()
    {
        var service = new RandomDataService([new FixedGenerator(DataType.City, "Testville")]);

        Assert.Equal(["Testville", "Testville", "Testville"], service.Generate(DataType.City, 3));
    }

    [Fact]
    public void Constructor_WithDuplicateGenerators_Throws()
    {
        IDataGenerator[] generators =
        [
            new FixedGenerator(DataType.City, "A"),
            new FixedGenerator(DataType.City, "B"),
        ];

        Assert.Throws<ArgumentException>(() => new RandomDataService(generators));
    }

    [Fact]
    public void Constructor_WithNullGenerators_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new RandomDataService((IEnumerable<IDataGenerator>)null!));
    }

    [Fact]
    public void CreateDefaultGenerators_CoversEveryDataTypeOnce()
    {
        var generators = RandomDataService.CreateDefaultGenerators(new Random(1));

        Assert.Equal(
            Enum.GetValues<DataType>().OrderBy(t => t),
            generators.Select(g => g.DataType).OrderBy(t => t));
    }

    private sealed class FixedGenerator(DataType dataType, string value) : IDataGenerator
    {
        public DataType DataType => dataType;

        public string Generate() => value;
    }
}
