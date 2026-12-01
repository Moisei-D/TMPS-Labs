namespace TMPSLabs.Lab4.Configuration;

public interface IGameConfig
{
    Difficulty Difficulty { get; }

    void SetDifficulty(Difficulty difficulty);
}
