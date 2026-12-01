using TMPSLabs.Lab4.Abstractions;

namespace TMPSLabs.Lab4.Infrastructure;

public sealed class ConsoleGameInput : IGameInput
{
    public string? ReadLine()
    {
        return Console.ReadLine();
    }
}
