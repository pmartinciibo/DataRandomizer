using DataRandomizer.Cli;

namespace DataRandomizer.Tests.Cli;

public class ArgumentParserTests
{
    [Theory]
    [InlineData("City", "10", DataType.City, 10)]
    [InlineData("State", "1", DataType.State, 1)]
    [InlineData("FirstName", "5", DataType.FirstName, 5)]
    [InlineData("LastName", "3", DataType.LastName, 3)]
    [InlineData("PostalCode", "7", DataType.PostalCode, 7)]
    [InlineData("PhoneNumber", "1000000", DataType.PhoneNumber, 1_000_000)]
    public void Parse_ValidArguments_Succeeds(string type, string count, DataType expectedType, int expectedCount)
    {
        var result = ArgumentParser.Parse([type, count]);

        Assert.True(result.IsSuccess, result.Error);
        Assert.Equal(expectedType, result.DataType);
        Assert.Equal(expectedCount, result.Count);
        Assert.Null(result.Error);
    }

    [Theory]
    [InlineData("city")]
    [InlineData("CITY")]
    [InlineData("phonenumber")]
    [InlineData(" City ")]
    public void Parse_DataType_IsCaseInsensitiveAndTrimmed(string type)
    {
        var result = ArgumentParser.Parse([type, "2"]);

        Assert.True(result.IsSuccess, result.Error);
    }

    [Theory]
    [InlineData()]
    [InlineData("City")]
    [InlineData("City", "5", "extra")]
    public void Parse_WrongNumberOfArguments_Fails(params string[] args)
    {
        var result = ArgumentParser.Parse(args);

        Assert.False(result.IsSuccess);
        Assert.Contains("Expected 2 arguments", result.Error);
    }

    [Theory]
    [InlineData("Country")]
    [InlineData("")]
    [InlineData("0")]      // Enum.TryParse would accept numeric values.
    [InlineData("1")]
    [InlineData("City,State")] // Enum.TryParse would accept flag-style lists.
    public void Parse_UnknownDataType_Fails(string type)
    {
        var result = ArgumentParser.Parse([type, "5"]);

        Assert.False(result.IsSuccess);
        Assert.Contains("Unknown data type", result.Error);
        Assert.Contains("PhoneNumber", result.Error); // Lists valid types.
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-3")]
    [InlineData("abc")]
    [InlineData("2.5")]
    [InlineData("")]
    [InlineData("1000001")]
    [InlineData("99999999999")] // Overflows int.
    public void Parse_InvalidCount_Fails(string count)
    {
        var result = ArgumentParser.Parse(["City", count]);

        Assert.False(result.IsSuccess);
        Assert.Contains("Count must be", result.Error);
    }

    [Fact]
    public void Parse_NullArgs_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => ArgumentParser.Parse(null!));
    }
}
