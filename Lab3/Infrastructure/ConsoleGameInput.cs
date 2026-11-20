using TMPSLabs.Lab3.Abstractions;

namespace TMPSLabs.Lab3.Infrastructure;

public sealed class ConsoleGameInput : IGameInput
{
    public string? ReadLine()
    {
        return Console.ReadLine();
    }
}
