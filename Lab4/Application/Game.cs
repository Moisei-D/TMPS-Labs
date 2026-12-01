using TMPSLabs.Lab4.Abstractions;
using TMPSLabs.Lab4.Configuration;
using TMPSLabs.Lab4.Domain.Characters;
using TMPSLabs.Lab4.Domain.Items;
using TMPSLabs.Lab4.Domain.Items.Enchantments;
using TMPSLabs.Lab4.Domain.Mementos;
using TMPSLabs.Lab4.Domain.World;
using TMPSLabs.Lab4.Domain.World.Visitors;
using TMPSLabs.Lab4.Services;

namespace TMPSLabs.Lab4.Application;

public sealed class Game
{
    private readonly Player _player;
    private readonly Dungeon _dungeon;
    private readonly CheckpointHistory _checkpoints;
    private readonly CommandParser _commandParser;
    private readonly CombatService _combatService;
    private readonly MapRenderer _mapRenderer;
    private readonly IGameConfig _config;
    private readonly IGameInput _input;
    private readonly IGameOutput _output;
    private bool _isRunning = true;
    private bool _hasWon;

    public Game(
        Player player,
        Dungeon dungeon,
        CheckpointHistory checkpoints,
        CommandParser commandParser,
        CombatService combatService,
        MapRenderer mapRenderer,
        IGameConfig config,
        IGameInput input,
        IGameOutput output)
    {
        _player = player;
        _dungeon = dungeon;
        _checkpoints = checkpoints;
        _commandParser = commandParser;
        _combatService = combatService;
        _mapRenderer = mapRenderer;
        _config = config;
        _input = input;
        _output = output;
    }

    public void Run()
    {
        _output.WriteLine("Dungeon Game - Lab 4", OutputColor.Cyan);
        ChooseDifficulty();
        _output.WriteLine("Type 'help' to see the available commands.");
        DescribeCurrentRoom();

        while (_isRunning && _player.IsAlive && !_hasWon)
        {
            _output.Write("\n> ", OutputColor.Blue);
            string? input = _input.ReadLine();

            if (input is null)
            {
                _isRunning = false;
                continue;
            }

            Execute(_commandParser.Parse(input));

            if (!_player.IsAlive && _checkpoints.HasCheckpoints)
            {
                TryOfferCheckpointOnDeath();
            }
        }

        if (!_player.IsAlive)
        {
            _output.WriteLine("You have fallen in the dungeon.");
        }
        else if (_hasWon)
        {
            _output.WriteLine("The drake collapses. You conquered the dungeon!", OutputColor.Green);
        }

        ShowEndGameSummary();
        _output.WriteLine("Game over.");
    }

    private void Execute(GameCommand command)
    {
        switch (command.Type)
        {
            case CommandType.Look:
                DescribeCurrentRoom();
                break;
            case CommandType.Move:
                Move(command.Argument);
                break;
            case CommandType.Attack:
                Attack();
                break;
            case CommandType.Heal:
                Heal();
                break;
            case CommandType.Stats:
                ShowStats();
                break;
            case CommandType.Take:
                Take();
                break;
            case CommandType.Equip:
                Equip(command.Argument);
                break;
            case CommandType.Enchant:
                Enchant();
                break;
            case CommandType.Save:
                SaveCheckpoint();
                break;
            case CommandType.Restore:
                RestoreCheckpoint();
                break;
            case CommandType.Progress:
                ShowProgress();
                break;
            case CommandType.Help:
                ShowHelp();
                break;
            case CommandType.Quit:
                _isRunning = false;
                break;
            default:
                _output.WriteLine(
                    "Unknown command. Type 'help' for assistance.",
                    OutputColor.Red);
                break;
        }
    }

    private void Move(string? directionText)
    {
        if (!Enum.TryParse(directionText, ignoreCase: true, out Direction direction))
        {
            _output.WriteLine(
                "Choose north, east, south or west.",
                OutputColor.Red);
            return;
        }

        if (_player.CurrentRoom.Enemy?.IsAlive == true)
        {
            _output.WriteLine(
                "You cannot leave while an enemy blocks the way.",
                OutputColor.Red);
            return;
        }

        if (!_player.CurrentRoom.TryGetExit(direction, out Room? destination) ||
            destination is null)
        {
            _output.WriteLine(
                "There is no passage in that direction.",
                OutputColor.Red);
            return;
        }

        _player.MoveTo(destination);
        DescribeCurrentRoom();
    }

    private void Attack()
    {
        Enemy? enemy = _player.CurrentRoom.Enemy;

        if (enemy is null || !enemy.IsAlive)
        {
            _output.WriteLine("There is nothing here to attack.");
            return;
        }

        _combatService.ResolveRound(_player, enemy);

        if (enemy is { IsBoss: true, IsAlive: false })
        {
            _hasWon = true;
        }
    }

    private void Heal()
    {
        if (_player.Potions <= 0)
        {
            _output.WriteLine("You have no healing potions left.", OutputColor.Red);
            return;
        }

        if (_player.Health >= _player.MaximumHealth)
        {
            _output.WriteLine("You are already at full health.");
            return;
        }

        string previousState = _player.State.Name;
        int restored = _player.UsePotion();

        _output.WriteLine(
            $"You drink a potion and recover {restored} HP ({_player.Health}/{_player.MaximumHealth} HP, " +
            $"{_player.Potions} left).",
            OutputColor.Green);

        if (_player.State.Name != previousState)
        {
            _output.WriteLine(
                $"Your condition shifts to [{_player.State.Name}]!",
                OutputColor.Yellow);
        }
    }

    private void SaveCheckpoint()
    {
        IGameMemento memento = CreateMemento();
        _checkpoints.Save(memento);

        _output.WriteLine(
            $"Checkpoint saved in {memento.RoomName} ({memento.PlayerHealth}/{_player.MaximumHealth} HP). " +
            $"Saved checkpoints: {_checkpoints.Count}.",
            OutputColor.Green);
    }

    private void RestoreCheckpoint()
    {
        if (!_checkpoints.TryRestore(out IGameMemento? memento) || memento is null)
        {
            _output.WriteLine("There is no saved checkpoint to restore.", OutputColor.Red);
            return;
        }

        RestoreMemento(memento);
        _output.WriteLine(
            $"Checkpoint restored in {memento.RoomName} ({_player.Health}/{_player.MaximumHealth} HP, " +
            $"[{_player.State.Name}]).",
            OutputColor.Green);
        DescribeCurrentRoom();
    }

    private void TryOfferCheckpointOnDeath()
    {
        _output.WriteLine("You have fallen in the dungeon.", OutputColor.Red);
        _output.Write("Restore your last checkpoint? (yes/no): ", OutputColor.Blue);
        string? answer = _input.ReadLine();

        if (answer is not null &&
            (answer.Trim().Equals("yes", StringComparison.OrdinalIgnoreCase) ||
             answer.Trim().Equals("y", StringComparison.OrdinalIgnoreCase)))
        {
            RestoreCheckpoint();
        }
    }

    // Originator side of Memento: captures and restores player + room state.
    private IGameMemento CreateMemento()
    {
        PlayerSnapshot playerSnapshot = _player.CreateSnapshot();
        List<RoomSnapshot> roomSnapshots = _dungeon.Rooms
            .Select(room => room.CreateSnapshot())
            .ToList();

        return new GameMemento(playerSnapshot, roomSnapshots);
    }

    private void RestoreMemento(IGameMemento memento)
    {
        if (memento is not GameMemento gameMemento)
        {
            throw new ArgumentException("Unsupported memento type.", nameof(memento));
        }

        foreach (RoomSnapshot roomSnapshot in gameMemento.Rooms)
        {
            roomSnapshot.Room.RestoreSnapshot(roomSnapshot);
        }

        _player.RestoreSnapshot(gameMemento.Player);
        _hasWon = false;
    }

    private void ChooseDifficulty()
    {
        while (true)
        {
            _output.Write("Choose difficulty (easy, medium, hard): ", OutputColor.Blue);
            string? input = _input.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                _config.SetDifficulty(Difficulty.Medium);
                break;
            }

            if (Enum.TryParse(input.Trim(), ignoreCase: true, out Difficulty difficulty))
            {
                _config.SetDifficulty(difficulty);
                break;
            }

            _output.WriteLine("Unknown difficulty.", OutputColor.Red);
        }

        _output.WriteLine($"Difficulty: {_config.Difficulty}", OutputColor.Yellow);
    }

    private void Take()
    {
        IWeapon? weapon = _player.CurrentRoom.TakeLoot();

        if (weapon is null)
        {
            _output.WriteLine("There is nothing here to take.");
            return;
        }

        _player.AddWeapon(weapon);
        _output.WriteLine(
            $"You pick up the {weapon.Name} ({weapon.MinimumDamage}-{weapon.MaximumDamage} damage). " +
            "Use 'equip <weapon>' to wield it.",
            OutputColor.Yellow);
    }

    private void Equip(string? weaponName)
    {
        if (string.IsNullOrWhiteSpace(weaponName) || !_player.TryEquip(weaponName))
        {
            _output.WriteLine(
                "You do not carry that weapon.",
                OutputColor.Red);
            return;
        }

        IWeapon equipped = _player.EquippedWeapon;
        _output.WriteLine(
            $"You wield the {equipped.Name} ({equipped.MinimumDamage}-{equipped.MaximumDamage} damage).",
            OutputColor.Yellow);
    }

    private void Enchant()
    {
        Enchantment? enchantment = _player.CurrentRoom.TakeEnchantment();

        if (enchantment is null)
        {
            _output.WriteLine("Nothing here can enchant your weapon.");
            return;
        }

        IWeapon original = _player.EquippedWeapon;
        IWeapon enchanted = enchantment.ApplyTo(original);
        _player.ReplaceWeapon(original, enchanted);

        _output.WriteLine(
            $"The {enchantment.Name} empowers your {original.Name}. " +
            $"It is now a {enchanted.Name} ({enchanted.MinimumDamage}-{enchanted.MaximumDamage} damage).",
            OutputColor.Green);
    }

    private void ShowProgress()
    {
        // Visitor 1: traverses the Composite tree respecting fog of war.
        var visitor = new ProgressVisitor();
        _dungeon.Root.Accept(visitor);

        foreach (string line in visitor.Lines)
        {
            _output.WriteLine(line, OutputColor.Cyan);
        }
    }

    private void ShowEndGameSummary()
    {
        // Visitor 2: traverses the entire Composite tree at the end of the run.
        var visitor = new EndGameSummaryVisitor();
        _dungeon.Root.Accept(visitor);

        foreach (string line in visitor.BuildReport())
        {
            _output.WriteLine(line, OutputColor.Cyan);
        }
    }

    private void DescribeCurrentRoom()
    {
        Room room = _player.CurrentRoom;
        _output.WriteLine($"\n{room.Name}", OutputColor.Cyan);
        _output.WriteLine(room.Description);

        if (room.Enemy?.IsAlive == true)
        {
            _output.WriteLine(
                $"A {room.Enemy.Name} blocks your path ({room.Enemy.Health} HP).",
                OutputColor.Red);
        }

        if (room.Loot is not null)
        {
            _output.WriteLine(
                $"Loot on the floor: {room.Loot.Name} ({room.Loot.MinimumDamage}-{room.Loot.MaximumDamage} damage).",
                OutputColor.Yellow);
        }

        if (room.Enchantment is not null)
        {
            _output.WriteLine(
                $"{room.Enchantment.Description} Type 'enchant' to use the {room.Enchantment.Name}.",
                OutputColor.Green);
        }

        foreach (string line in _mapRenderer.Render(_player))
        {
            _output.WriteLine(line, OutputColor.Cyan);
        }

        string exits = string.Join(
            ", ",
            room.AvailableDirections.Select(
                direction => direction.ToString().ToLowerInvariant()));

        _output.WriteLine($"Exits: {exits}", OutputColor.DarkGray);
    }

    private void ShowStats()
    {
        _output.WriteLine(
            $"{_player.Name}: {_player.Health}/{_player.MaximumHealth} HP [{_player.State.Name}] | " +
            $"Potions: {_player.Potions} | Checkpoints: {_checkpoints.Count}",
            OutputColor.Green);
        _output.WriteLine(
            "Weapons: " + string.Join(", ", _player.Inventory.Select(weapon =>
            {
                string label = $"{weapon.Name} ({weapon.MinimumDamage}-{weapon.MaximumDamage})";
                return weapon == _player.EquippedWeapon ? $"[{label}]" : label;
            })),
            OutputColor.Yellow);
    }

    private void ShowHelp()
    {
        _output.WriteLine(
            "Commands: look, move <direction>, north/east/south/west, " +
            "attack, heal, take, equip <weapon>, enchant, save, restore, " +
            "progress, stats, help, quit");
    }
}
