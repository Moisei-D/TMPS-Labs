namespace TMPSLabs.Lab3.Configuration;

public interface IGameConfig
{
    Difficulty Difficulty { get; }

    void SetDifficulty(Difficulty difficulty);
}
