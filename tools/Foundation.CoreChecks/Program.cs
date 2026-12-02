using System;
using AlcheBoom.Contracts;
using AlcheBoom.Simulation;

// Optional engine-independent executable check. This is not Unity/PlayMode evidence.
internal static class Program
{
    private static int Main()
    {
        try
        {
            var simulation = new FoundationSimulation();
            var frame = new InputFrame(7, InputContext.Gameplay, false,
                new SlotInput(InputButtons.Up | InputButtons.Primary, InputButtons.Primary, 0),
                new SlotInput(InputButtons.Left, 0, InputButtons.Primary), default);
            FoundationSnapshot first = simulation.Commit(frame);
            simulation.Commit(new InputFrame(8, InputContext.Menu, true, default, default, default));
            Require(first.Input.Player1.Held == (InputButtons.Up | InputButtons.Primary), "Snapshot alias leaked");
            Require(first.Input.Player2.Released == InputButtons.Primary, "Slot data lost");
            Require(first.Revision == 1 && simulation.ReadSnapshot().Revision == 2, "Commit revision wrong");
            Require(first.Input.SampleTick == 7, "Sample units lost");
            Require(new FoundationSimulation().ReadSnapshot().Revision == 0, "Session state leaked");
            bool rejected = false;
            try { _ = new InputFrame(-1, InputContext.Menu, false, default, default, default); }
            catch (ArgumentOutOfRangeException) { rejected = true; }
            Require(rejected, "Negative sample accepted");
            rejected = false;
            try { _ = new InputFrame(0, (InputContext)99, false, default, default, default); }
            catch (ArgumentOutOfRangeException) { rejected = true; }
            Require(rejected, "Unknown context accepted");
            Console.WriteLine("PASS: 7 core assertions; C# 9; no UnityEngine. Unity compile/input/build remain untested.");
            return 0;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception.Message); return 1; }
    }

    private static void Require(bool valid, string message)
    {
        if (!valid) throw new InvalidOperationException(message);
    }
}
