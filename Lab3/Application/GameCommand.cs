namespace TMPSLabs.Lab3.Application;

public enum CommandType
{
    Look,
    Move,
    Attack,
    Stats,
    Take,
    Equip,
    Enchant,
    Progress,
    Help,
    Quit,
    Unknown
}

public sealed record GameCommand(CommandType Type, string? Argument = null);
