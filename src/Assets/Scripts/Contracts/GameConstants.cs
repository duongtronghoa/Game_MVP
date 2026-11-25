namespace AlcheBoom.Contracts
{
    public static class GameConstants
    {
        // Grid Configuration
        public const int GridWidth = 15;
        public const int GridHeight = 13;
        public const int TotalCells = GridWidth * GridHeight;

        // Deterministic Simulation
        public const int FixedTickRate = 60;
        public const float FixedDeltaTime = 1f / FixedTickRate;

        // Baseline Character Stats (Balanced PvP baseline)
        public const int BaselineHP = 1;
        public const int BaselineBombCapacity = 1;
        public const int BaselineBlastRange = 2;
        public const int BaselineMoveSubTicks = 15; // 15 ticks per cell = 4 cells/sec
        public const int BaselineMaxHP = 3;
        public const int MaxBombCapacity = 5;
        public const int MaxBlastRange = 5;
        public const int MaxBeltSlots = 3;

        // Timers & Durations (in simulation ticks @ 60Hz)
        public const int DefaultFuseTicks = 180;          // 3.0s
        public const int OverloadStunTicks = 72;           // 1.2s
        public const int SmokeDurationTicks = 180;         // 3.0s
        public const int IceDurationTicks = 480;           // 8.0s
        public const int AegisDurationTicks = 180;         // 3.0s
        public const int AshSiphonRefundTicks = 60;        // 1.0s refund per destroyed crate
        public const int IceSlideSubTicks = 6;             // Fast slide tick interval

        // Skill Cooldowns (Balanced for tactical pacing)
        public const int IgnisCooldownTicks = 16 * 60;    // 16s
        public const int ZephyrCooldownTicks = 18 * 60;   // 18s
        public const int TerraCooldownTicks = 22 * 60;    // 22s
        public const int AquaCooldownTicks = 20 * 60;     // 20s

        // Item Drop Rates (CFG-02)
        public const float CrateEmptyChance = 0.40f;
        public const float CratePassiveItemChance = 0.35f;
        public const float CrateBeltElixirChance = 0.15f;
        public const float CrateCrystalChance = 0.10f;
    }
}

