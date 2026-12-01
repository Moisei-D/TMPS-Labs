namespace TMPSLabs.Lab4.Domain.Characters.States;

// Active above 50% health: balanced combat with no modifiers.
public sealed class SteadyState : IPlayerState
{
    public string Name => "Steady";

    public int ModifyOutgoingDamage(int baseDamage) => baseDamage;

    public int ModifyIncomingDamage(int incomingDamage) => incomingDamage;

    public void EvaluateTransition(Player player)
    {
        if (player.Health * 4 <= player.MaximumHealth)
        {
            player.TransitionTo(new LastStandState());
        }
        else if (player.Health * 2 <= player.MaximumHealth)
        {
            player.TransitionTo(new BloodiedState());
        }
    }
}
