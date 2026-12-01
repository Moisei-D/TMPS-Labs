namespace TMPSLabs.Lab4.Domain.Characters.States;

// Active at or below 50% health (above 25%): adrenaline adds +2 attack damage.
public sealed class BloodiedState : IPlayerState
{
    private const int BonusDamage = 2;

    public string Name => "Bloodied";

    public int ModifyOutgoingDamage(int baseDamage) => baseDamage + BonusDamage;

    public int ModifyIncomingDamage(int incomingDamage) => incomingDamage;

    public void EvaluateTransition(Player player)
    {
        if (player.Health * 2 > player.MaximumHealth)
        {
            player.TransitionTo(new SteadyState());
        }
        else if (player.Health * 4 <= player.MaximumHealth)
        {
            player.TransitionTo(new LastStandState());
        }
    }
}
