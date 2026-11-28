using DataRandomizer.Data;

namespace DataRandomizer.Tests.Data;

public class DataListsTests
{
    public static TheoryData<string, IReadOnlyList<string>> AllLists => new()
    {
        { nameof(DataLists.Cities), DataLists.Cities },
        { nameof(DataLists.States), DataLists.States },
        { nameof(DataLists.FirstNames), DataLists.FirstNames },
        { nameof(DataLists.LastNames), DataLists.LastNames },
    };

    [Theory]
    [MemberData(nameof(AllLists))]
    public void List_IsNotEmpty(string name, IReadOnlyList<string> values)
    {
        Assert.True(values.Count > 0, $"{name} should not be empty.");
    }

    [Theory]
    [MemberData(nameof(AllLists))]
    public void List_HasNoBlankEntries(string name, IReadOnlyList<string> values)
    {
        Assert.All(values, v => Assert.False(string.IsNullOrWhiteSpace(v), $"{name} contains a blank entry."));
    }

    [Theory]
    [MemberData(nameof(AllLists))]
    public void List_HasNoDuplicates(string name, IReadOnlyList<string> values)
    {
        var duplicates = values.GroupBy(v => v, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        Assert.True(duplicates.Count == 0, $"{name} has duplicates: {string.Join(", ", duplicates)}");
    }

    [Theory]
    [MemberData(nameof(AllLists))]
    public void List_HasNoLeadingOrTrailingWhitespace(string name, IReadOnlyList<string> values)
    {
        Assert.All(values, v => Assert.True(v == v.Trim(), $"{name} entry '{v}' has extra whitespace."));
    }

    [Fact]
    public void States_ContainsAllFiftyStates()
    {
        Assert.Equal(50, DataLists.States.Count);
    }
}
