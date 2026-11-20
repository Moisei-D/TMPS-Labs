using TMPSLabs.Lab3.Domain.Prototypes;

namespace TMPSLabs.Lab3.Domain.Items;

public interface IWeapon : IPrototype<IWeapon>
{
    string Name { get; }
    int MinimumDamage { get; }
    int MaximumDamage { get; }
}
