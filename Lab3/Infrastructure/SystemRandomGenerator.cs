using TMPSLabs.Lab3.Abstractions;

namespace TMPSLabs.Lab3.Infrastructure;

public sealed class SystemRandomGenerator : IRandomGenerator
{
    public int Next(int minimumInclusive, int maximumExclusive)
    {
        return Random.Shared.Next(minimumInclusive, maximumExclusive);
    }
}
