namespace TMPSLabs.Lab4.Domain.Characters.States;

// Active at or below 25% health: desperate fury adds +3 attack damage and
// reduces incoming hits by 1 (to a minimum of 1).
public sealed class LastStandState : IPlayerState
{
    private const int BonusDamage = 3;
    private const int DamageReduction = 1;

    public string Name => "Last Stand";

    public int ModifyOutgoingDamage(int baseDamage) => baseDamage + BonusDamage;

    public int ModifyIncomingDamage(int incomingDamage) =>
        Math.Max(1, incomingDamage - DamageReduction);

    public void EvaluateTransition(Player player)
    {
        if (player.Health * 2 > player.MaximumHealth)
        {
            player.TransitionTo(new SteadyState());
        }
        else if (player.Health * 4 > player.MaximumHealth)
        {
            player.TransitionTo(new BloodiedState());
        }
    }
}
