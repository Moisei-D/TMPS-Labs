using TMPSLabs.Lab4.Domain.Prototypes;

namespace TMPSLabs.Lab4.Domain.Items;

public interface IWeapon : IPrototype<IWeapon>
{
    string Name { get; }
    int MinimumDamage { get; }
    int MaximumDamage { get; }
}
