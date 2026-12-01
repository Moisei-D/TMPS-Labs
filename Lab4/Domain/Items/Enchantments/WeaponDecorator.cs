namespace TMPSLabs.Lab4.Domain.Items.Enchantments;

// Decorator: wraps another IWeapon and forwards to it by default.
// Concrete enchantments override only the members they change.
public abstract class WeaponDecorator : IWeapon
{
    protected WeaponDecorator(IWeapon inner)
    {
        Inner = inner;
    }

    protected IWeapon Inner { get; }

    public virtual string Name => Inner.Name;
    public virtual int MinimumDamage => Inner.MinimumDamage;
    public virtual int MaximumDamage => Inner.MaximumDamage;

    // Each decorator clones the weapon it wraps, so a decorated weapon
    // still works with the Prototype registry from Lab 2.
    public abstract IWeapon Clone();
}
