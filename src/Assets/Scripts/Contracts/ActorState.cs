namespace AlcheBoom.Contracts
{
    public struct ActorState
    {
        public int Id;
        public ActorKind Kind;
        public CharacterClass Class;
        public CellCoord Coord;
        public Direction Facing;

        public int HP;
        public int MaxHP;
        public int MoveSubTicks;      // Ticks needed to traverse 1 cell
        public int MoveProgressTicks; // Current progress towards next cell
        public Direction PendingMoveDir;

        public int BombCapacity;
        public int ActiveBombs;
        public int BlastRange;

        public int SkillCooldownTicks;
        public int MaxSkillCooldownTicks;
        public int AegisShieldTicks;
        public int StunTicks;

        // Ice slide physics state
        public bool IsSliding;
        public Direction SlideDirection;
        public int SlideProgressTicks;

        public bool IsAlive;
        public int CrystalsCollected;

        // Belt inventory (Fixed 3 slots)
        public ItemKind BeltSlot0;
        public ItemKind BeltSlot1;
        public ItemKind BeltSlot2;

        public bool HasAegisShield => AegisShieldTicks > 0;
        public bool IsStunned => StunTicks > 0;
        public bool CanMove => IsAlive && !IsStunned && !IsSliding;
        public bool CanUseSkill => IsAlive && !IsStunned && SkillCooldownTicks <= 0;
    }
}

