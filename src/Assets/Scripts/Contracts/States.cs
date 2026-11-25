namespace AlcheBoom.Contracts
{
    public struct TileState
    {
        public TileKind Kind;
        public ElementKind Element;
        public int ElementDurationTicks;
        public int SmokeTicks;
        public int FireTicks;
        public ItemKind ContainedItem;

        public bool IsPassable => (Kind == TileKind.Empty || Kind == TileKind.HazardPuddle) && FireTicks <= 0;
        public bool IsIceFloor => Kind == TileKind.HazardPuddle && Element == ElementKind.Ice;
        public bool IsCoveredInSmoke => SmokeTicks > 0;
        public bool IsOnFire => FireTicks > 0;
    }

    public struct BombState
    {
        public int Id;
        public int OwnerId;
        public CellCoord Coord;
        public int FuseTicks;
        public int BlastRange;
        public ElementKind PrimedElement;
        public bool IsActive;

        public bool IsDetonating => FuseTicks <= 0 && IsActive;
    }
}

