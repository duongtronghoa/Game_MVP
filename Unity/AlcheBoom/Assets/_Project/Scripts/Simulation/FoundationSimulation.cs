using AlcheBoom.Contracts;

namespace AlcheBoom.Simulation
{
    // A diagnostic state owner, deliberately not a gameplay/world simulation.
    public sealed class FoundationSimulation : IFoundationSimulation
    {
        private FoundationSnapshot current;

        public FoundationSnapshot Commit(InputFrame frame)
        {
            current = new FoundationSnapshot(checked(current.Revision + 1), frame);
            return current;
        }

        public FoundationSnapshot ReadSnapshot() => current;
    }
}
