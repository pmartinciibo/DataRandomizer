using DataRandomizer.Generators;

namespace DataRandomizer.Tests.Generators;

public class ListDataGeneratorTests
{
    private static readonly string[] Values = ["Alpha", "Bravo", "Charlie"];

    [Fact]
    public void DataType_ReturnsValuePassedToConstructor()
    {
        var generator = new ListDataGenerator(DataType.City, Values, new Random(1));

        Assert.Equal(DataType.City, generator.DataType);
    }

    [Fact]
    public void Generate_AlwaysReturnsValueFromList()
    {
        var generator = new ListDataGenerator(DataType.City, Values, new Random(1));

        for (int i = 0; i < 500; i++)
        {
            Assert.Contains(generator.Generate(), Values);
        }
    }

    [Fact]
    public void Generate_EventuallyReturnsEveryValue()
    {
        var generator = new ListDataGenerator(DataType.City, Values, new Random(1));

        var seen = Enumerable.Range(0, 500).Select(_ => generator.Generate()).ToHashSet();

        Assert.Equal(Values.Length, seen.Count);
    }

    [Fact]
    public void Generate_WithSameSeed_ReturnsSameSequence()
    {
        var first = new ListDataGenerator(DataType.City, Values, new Random(42));
        var second = new ListDataGenerator(DataType.City, Values, new Random(42));

        var a = Enumerable.Range(0, 20).Select(_ => first.Generate());
        var b = Enumerable.Range(0, 20).Select(_ => second.Generate());

        Assert.Equal(a, b);
    }

    [Fact]
    public void Generate_WithSingleValue_ReturnsThatValue()
    {
        var generator = new ListDataGenerator(DataType.State, ["Ohio"], new Random(1));

        Assert.Equal("Ohio", generator.Generate());
    }

    [Fact]
    public void Constructor_WithEmptyList_Throws()
    {
        Assert.Throws<ArgumentException>(() => new ListDataGenerator(DataType.City, [], new Random(1)));
    }

    [Fact]
    public void Constructor_WithNullList_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ListDataGenerator(DataType.City, null!, new Random(1)));
    }

    [Fact]
    public void Constructor_WithNullRandom_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ListDataGenerator(DataType.City, Values, null!));
    }
}
