namespace TMPSLabs.Lab4.Domain.Items.Enchantments;

public sealed class FlamingWeapon : WeaponDecorator
{
    private const int FireDamage = 2;

    public FlamingWeapon(IWeapon inner) : base(inner)
    {
    }

    public override string Name => $"Flaming {Inner.Name}";
    public override int MinimumDamage => Inner.MinimumDamage + FireDamage;
    public override int MaximumDamage => Inner.MaximumDamage + FireDamage;

    public override IWeapon Clone()
    {
        return new FlamingWeapon(Inner.Clone());
    }
}
