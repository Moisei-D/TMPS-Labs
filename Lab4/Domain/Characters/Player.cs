using TMPSLabs.Lab4.Domain.Characters.States;
using TMPSLabs.Lab4.Domain.Items;
using TMPSLabs.Lab4.Domain.Mementos;
using TMPSLabs.Lab4.Domain.World;

namespace TMPSLabs.Lab4.Domain.Characters;

public sealed class Player
{
    private const int InitialPotions = 2;
    private const int PotionHealing = 12;

    private readonly List<IWeapon> _inventory = new();

    public Player(
        string name,
        int maximumHealth,
        IWeapon equippedWeapon,
        Room currentRoom)
    {
        Name = name;
        MaximumHealth = maximumHealth;
        Health = maximumHealth;
        Potions = InitialPotions;
        EquippedWeapon = equippedWeapon;
        CurrentRoom = currentRoom;
        State = new SteadyState();
        _inventory.Add(equippedWeapon);
        currentRoom.MarkVisited();
    }

    public string Name { get; }

    public int MaximumHealth { get; }

    public int Health { get; private set; }

    public int Potions { get; private set; }

    public IWeapon EquippedWeapon { get; private set; }

    public IReadOnlyList<IWeapon> Inventory => _inventory;

    public Room CurrentRoom { get; private set; }

    public IPlayerState State { get; private set; }

    public bool IsAlive => Health > 0;

    public void TransitionTo(IPlayerState state)
    {
        State = state;
    }

    public void MoveTo(Room room)
    {
        CurrentRoom = room;
        room.MarkVisited();
    }

    public void AddWeapon(IWeapon weapon)
    {
        _inventory.Add(weapon);
    }

    public bool TryEquip(string weaponName)
    {
        IWeapon? weapon = _inventory.FirstOrDefault(
            item => item.Name.Equals(weaponName, StringComparison.OrdinalIgnoreCase));

        if (weapon is null)
        {
            return false;
        }

        EquippedWeapon = weapon;
        return true;
    }

    public void ReplaceWeapon(IWeapon current, IWeapon replacement)
    {
        int index = _inventory.IndexOf(current);

        if (index < 0)
        {
            throw new InvalidOperationException($"{current.Name} is not in the inventory.");
        }

        _inventory[index] = replacement;

        if (EquippedWeapon == current)
        {
            EquippedWeapon = replacement;
        }
    }

    public int ModifyOutgoingDamage(int baseDamage)
    {
        return State.ModifyOutgoingDamage(baseDamage);
    }

    public int TakeDamage(int amount)
    {
        int actualDamage = State.ModifyIncomingDamage(amount);
        Health = Math.Max(0, Health - actualDamage);

        if (IsAlive)
        {
            State.EvaluateTransition(this);
        }

        return actualDamage;
    }

    public int UsePotion()
    {
        if (Potions <= 0 || Health >= MaximumHealth)
        {
            return 0;
        }

        Potions--;
        int previousHealth = Health;
        Health = Math.Min(MaximumHealth, Health + PotionHealing);
        State.EvaluateTransition(this);
        return Health - previousHealth;
    }

    internal PlayerSnapshot CreateSnapshot()
    {
        List<IWeapon> clonedInventory = _inventory.Select(weapon => weapon.Clone()).ToList();
        int equippedIndex = Math.Max(0, _inventory.IndexOf(EquippedWeapon));

        return new PlayerSnapshot(
            Health,
            Potions,
            clonedInventory,
            equippedIndex,
            CurrentRoom);
    }

    internal void RestoreSnapshot(PlayerSnapshot snapshot)
    {
        Health = snapshot.Health;
        Potions = snapshot.Potions;
        CurrentRoom = snapshot.CurrentRoom;

        _inventory.Clear();
        foreach (IWeapon weapon in snapshot.Inventory)
        {
            _inventory.Add(weapon.Clone());
        }

        EquippedWeapon = _inventory[snapshot.EquippedIndex];

        State = new SteadyState();
        State.EvaluateTransition(this);
    }
}
