namespace TMPSLabs.Lab4.Domain.Items.Enchantments;

// A one-time source of an enchantment placed in a room. It knows which
// decorator to wrap around the weapon it is applied to.
public sealed class Enchantment
{
    private readonly Func<IWeapon, IWeapon> _apply;

    private Enchantment(string name, string description, Func<IWeapon, IWeapon> apply)
    {
        Name = name;
        Description = description;
        _apply = apply;
    }

    public string Name { get; }

    public string Description { get; }

    public IWeapon ApplyTo(IWeapon weapon)
    {
        return _apply(weapon);
    }

    public static Enchantment FlameRune() => new(
        "Flame Rune",
        "A flame rune glows on the pedestal.",
        weapon => new FlamingWeapon(weapon));

    public static Enchantment Whetstone() => new(
        "Whetstone",
        "An old whetstone rests between the skulls.",
        weapon => new SharpenedWeapon(weapon));

    public static Enchantment EmberBrazier() => new(
        "Ember Brazier",
        "White-hot embers crackle inside a runed brazier.",
        weapon => new FlamingWeapon(weapon));
}
