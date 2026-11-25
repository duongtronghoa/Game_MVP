namespace AlcheBoom.Contracts
{
    public enum TileKind : byte
    {
        Empty = 0,
        HardBlock = 1,
        SoftBlock = 2,     // Breakable crate
        HazardPuddle = 3  // Oil or Water surface
    }

    public enum ElementKind : byte
    {
        None = 0,
        Oil = 1,          // Primer: Combustible
        Water = 2,        // Primer: Conductive / Freezable
        Fire = 3,         // Trigger: Ignite / Cleanses
        Electric = 4,     // Trigger: Overload
        Ice = 5           // Trigger: Freeze / Shatter
    }

    public enum ReactionKind : byte
    {
        None = 0,
        Ignite = 1,       // Oil + Fire -> Inferno blast & Smoke
        Vaporize = 2,     // Water + Fire / Oil + Water -> Steam cleanse & knockback
        Overload = 3,     // Water + Electric -> Stun 1.2s & 50% fuse cut
        Freeze = 4,       // Water + Ice -> Frictionless ice floor (8s)
        Shatter = 5       // Ice floor + Explosion -> Diagonal shrapnel (1 dmg)
    }

    public enum ActorKind : byte
    {
        None = 0,
        Player1 = 1,
        Player2 = 2,
        Bot = 3,
        BossGolem = 4
    }

    public enum CharacterClass : byte
    {
        None = 0,
        Ignis = 1,        // Fire specialist
        Zephyr = 2,       // Wind / Mobility specialist
        Terra = 3,        // Earth / Heavy defense specialist
        Aqua = 4          // Water / Support & cleanse specialist
    }

    public enum ItemKind : byte
    {
        None = 0,
        SpeedBoots = 1,            // Permanent movement speed tier upgrade
        BombUp = 2,                // +1 Bomb Capacity (Max 5)
        FireUp = 3,                // +1 Blast Range (Max 5)
        AegisElixir = 4,           // Belt item: 3.0s Invulnerability shield
        SmokePotion = 5,           // Belt item: Fog of War smokescreen
        ConductiveElectrolyte = 6, // Belt item: Prime puddle with electric catalyst
        QuickFreezeCatalyst = 7,   // Belt item: Instant freeze
        AlchemicalCrystal = 8      // Persistent meta-currency
    }

    public enum GameMode : byte
    {
        StoryCampaign = 1,
        CoopDungeon = 2,
        LocalPvP = 3
    }
}

