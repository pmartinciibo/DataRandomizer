using DataRandomizer.Data;
using DataRandomizer.Generators;

namespace DataRandomizer;

/// <summary>
/// Returns collections of random values for a requested <see cref="DataType"/>.
/// </summary>
public class RandomDataService
{
    private readonly Dictionary<DataType, IDataGenerator> _generators;

    /// <summary>
    /// Creates a service with the default generators for every <see cref="DataType"/>.
    /// </summary>
    /// <param name="random">Optional random source; pass a seeded instance for repeatable output.</param>
    public RandomDataService(Random? random = null)
        : this(CreateDefaultGenerators(random ?? Random.Shared))
    {
    }

    /// <summary>
    /// Creates a service with a custom set of generators.
    /// </summary>
    public RandomDataService(IEnumerable<IDataGenerator> generators)
    {
        ArgumentNullException.ThrowIfNull(generators);
        _generators = new Dictionary<DataType, IDataGenerator>();
        foreach (var generator in generators)
        {
            if (!_generators.TryAdd(generator.DataType, generator))
            {
                throw new ArgumentException(
                    $"More than one generator was supplied for {generator.DataType}.", nameof(generators));
            }
        }
    }

    public IReadOnlyList<string> Generate(DataType dataType, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        if (!_generators.TryGetValue(dataType, out var generator))
        {
            throw new NotSupportedException($"No generator is registered for {dataType}.");
        }

        var results = new List<string>(count);
        for (int i = 0; i < count; i++)
        {
            results.Add(generator.Generate());
        }

        return results;
    }

    public static IReadOnlyList<IDataGenerator> CreateDefaultGenerators(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        return
        [
            new ListDataGenerator(DataType.City, DataLists.Cities, random),
            new ListDataGenerator(DataType.State, DataLists.States, random),
            new ListDataGenerator(DataType.FirstName, DataLists.FirstNames, random),
            new ListDataGenerator(DataType.LastName, DataLists.LastNames, random),
            new PostalCodeGenerator(random),
            new PhoneNumberGenerator(random),
        ];
    }
}
