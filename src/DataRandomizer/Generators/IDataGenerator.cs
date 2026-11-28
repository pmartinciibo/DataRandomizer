namespace DataRandomizer.Generators;

/// <summary>
/// Produces a single random value of one <see cref="DataType"/>.
/// </summary>
public interface IDataGenerator
{
    DataType DataType { get; }

    string Generate();
}
