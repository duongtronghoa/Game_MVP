namespace AlcheBoom.Contracts
{
    public struct InputFrame
    {
        public Direction MoveDirection;
        public bool PlantBomb;
        public bool UseSkill;
        public bool UseBeltItem;
        public byte SelectedBeltSlot; // 0, 1, 2

        public static InputFrame Empty => new InputFrame
        {
            MoveDirection = Direction.None,
            PlantBomb = false,
            UseSkill = false,
            UseBeltItem = false,
            SelectedBeltSlot = 0
        };
    }
}

