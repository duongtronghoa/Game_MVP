using System;
using AlcheBoom.Contracts;
using AlcheBoom.Simulation;
using NUnit.Framework;

namespace AlcheBoom.Tests.EditMode
{
    public sealed class FoundationCoreTests
    {
        [Test]
        public void SnapshotSurvivesLaterCommitAndNewSession()
        {
            var simulation = new FoundationSimulation();
            var first = simulation.Commit(new InputFrame(0, InputContext.Gameplay, false,
                new SlotInput(InputButtons.Up, InputButtons.Up, 0), default, default));
            simulation.Commit(new InputFrame(1, InputContext.Menu, true, default, default, default));
            Assert.That(first.Revision, Is.EqualTo(1));
            Assert.That(first.Input.Player1.Held, Is.EqualTo(InputButtons.Up));
            Assert.That(simulation.ReadSnapshot().Revision, Is.EqualTo(2));
            Assert.That(new FoundationSimulation().ReadSnapshot().Revision, Is.Zero);
        }

        [Test]
        public void InvalidDiagnosticUnitsAreRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new InputFrame(-1, InputContext.Menu, false, default, default, default));
            Assert.Throws<ArgumentOutOfRangeException>(() => new InputFrame(0, (InputContext)99, false, default, default, default));
        }
    }
}
