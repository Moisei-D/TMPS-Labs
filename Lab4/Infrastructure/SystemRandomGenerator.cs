using TMPSLabs.Lab4.Abstractions;

namespace TMPSLabs.Lab4.Infrastructure;

public sealed class SystemRandomGenerator : IRandomGenerator
{
    public int Next(int minimumInclusive, int maximumExclusive)
    {
        return Random.Shared.Next(minimumInclusive, maximumExclusive);
    }
}
