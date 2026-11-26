using TMPSLabs.Lab3.Domain.Items.Enchantments;
using TMPSLabs.Lab3.Domain.World;

namespace TMPSLabs.Lab3.Services;

public static class InitialDungeon
{
    public static Dungeon Create(IDungeonBuilder builder)
    {
        return builder
            .BeginZone("Catacombs")
                .AddRoom("gate", "Old Gate",
                    "Cold air flows through a cracked stone archway.", 0, 3)
                .AddRoom("crypt", "Dusty Crypt",
                    "Faded names cover the walls and loose stones crunch underfoot.", 0, 2,
                    "skeleton-guard")
                .AddRoom("shrine", "Silent Shrine",
                    "A pale beam of light falls across a stone pedestal.", 1, 2)
                .BeginZone("Burial Chambers")
                    .AddRoom("ossuary", "Ossuary",
                        "Skulls are stacked floor to ceiling in neat rows.", 1, 3)
                    .AddRoom("vault", "Sunken Vault",
                        "Carved sarcophagi stand half-submerged in black water.", 2, 3,
                        "bone-sentinel")
                .EndZone()
            .EndZone()
            .BeginZone("Drake Wing")
                .AddRoom("hall", "Torch Hall",
                    "Burnt-out torches line a long, soot-stained corridor.", 1, 1)
                .AddRoom("cloister", "Ashen Cloister",
                    "Cracked pillars frame a courtyard drifted with grey ash.", 2, 2)
                .AddRoom("forge", "Ember Forge",
                    "Ancient tongs rest beside a brazier that still radiates heat.", 3, 2)
                .AddRoom("armory", "Broken Armory",
                    "Rusted racks and shattered shields litter the floor.", 2, 1,
                    "troll")
                .BeginZone("Bone Throne")
                    .AddRoom("vestibule", "Scorched Vestibule",
                        "Claw marks gouge the obsidian floor before an archway of ribs.", 3, 1)
                    .AddRoom("lair", "Drake Lair",
                        "A mountain of bones rises in the dark. It is breathing.", 3, 0,
                        "bone-drake")
                .EndZone()
            .EndZone()
            .Connect("gate", Direction.North, "crypt")
            .Connect("crypt", Direction.East, "shrine")
            .Connect("shrine", Direction.South, "ossuary")
            .Connect("ossuary", Direction.East, "vault")
            .Connect("shrine", Direction.North, "hall")
            .Connect("shrine", Direction.East, "cloister")
            .Connect("vault", Direction.North, "cloister")
            .Connect("cloister", Direction.East, "forge")
            .Connect("cloister", Direction.North, "armory")
            .Connect("hall", Direction.East, "armory")
            .Connect("armory", Direction.East, "vestibule")
            .Connect("vestibule", Direction.North, "lair")
            .PlaceEnchantment("shrine", Enchantment.FlameRune())
            .PlaceEnchantment("ossuary", Enchantment.Whetstone())
            .PlaceEnchantment("forge", Enchantment.EmberBrazier())
            .StartAt("gate")
            .Build();
    }
}
