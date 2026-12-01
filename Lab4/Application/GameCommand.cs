namespace TMPSLabs.Lab4.Application;

public enum CommandType
{
    Look,
    Move,
    Attack,
    Heal,
    Stats,
    Take,
    Equip,
    Enchant,
    Save,
    Restore,
    Progress,
    Help,
    Quit,
    Unknown
}

public sealed record GameCommand(CommandType Type, string? Argument = null);
