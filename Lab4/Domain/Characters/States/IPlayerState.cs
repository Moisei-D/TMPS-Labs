namespace TMPSLabs.Lab4.Domain.Characters.States;

// State: encapsulates health-dependent combat modifiers and handles automatic
// transitions between Steady, Bloodied and Last Stand as player health changes.
public interface IPlayerState
{
    string Name { get; }

    int ModifyOutgoingDamage(int baseDamage);

    int ModifyIncomingDamage(int incomingDamage);

    void EvaluateTransition(Player player);
}
