namespace AlcheBoom.Contracts
{
    public struct SimulationSnapshot
    {
        public uint Tick;
        public int ActiveActorCount;
        public int ActiveBombCount;
        public bool IsGameOver;
        public int WinnerActorId; // -1 if ongoing, 0 if draw
    }

    public interface ISimulation
    {
        uint CurrentTick { get; }
        int MaxBombs { get; }
        void InitializeMap(int width, int height);
        void SetInput(int actorId, in InputFrame input);
        void Step(); // Deterministic 60Hz tick
        ref readonly TileState GetTile(int x, int y);
        ref readonly ActorState GetActor(int actorId);
        ref readonly BombState GetBomb(int index);
        SimulationSnapshot CaptureSnapshot();
    }
}

