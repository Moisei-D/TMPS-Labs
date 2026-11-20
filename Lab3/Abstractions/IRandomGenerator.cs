namespace TMPSLabs.Lab3.Abstractions;

public interface IRandomGenerator
{
    int Next(int minimumInclusive, int maximumExclusive);
}
