namespace TMPSLabs.Lab4.Domain.Items.Enchantments;

public sealed class SharpenedWeapon : WeaponDecorator
{
    private const int Sharpness = 2;

    public SharpenedWeapon(IWeapon inner) : base(inner)
    {
    }

    public override string Name => $"Sharpened {Inner.Name}";

    // A sharp edge makes weak hits less likely, but never above the maximum.
    public override int MinimumDamage =>
        Math.Min(Inner.MinimumDamage + Sharpness, Inner.MaximumDamage);

    public override IWeapon Clone()
    {
        return new SharpenedWeapon(Inner.Clone());
    }
}
