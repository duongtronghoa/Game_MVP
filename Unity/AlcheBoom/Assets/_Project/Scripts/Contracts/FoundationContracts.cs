using System;

namespace AlcheBoom.Contracts
{
    public enum InputContext { Menu, Gameplay, Results }

    [Flags]
    public enum InputButtons { None = 0, Up = 1, Left = 2, Down = 4, Right = 8, Primary = 16 }

    [Flags]
    public enum UiButtons
    {
        None = 0, Up = 1, Left = 2, Down = 4, Right = 8,
        Confirm = 16, Back = 32, Replay = 64, Quit = 128
    }

    public readonly struct SlotInput
    {
        public InputButtons Held { get; }
        public InputButtons Pressed { get; }
        public InputButtons Released { get; }

        public SlotInput(InputButtons held, InputButtons pressed, InputButtons released)
        {
            Held = held;
            Pressed = pressed;
            Released = released;
        }
    }

    public readonly struct UiInput
    {
        public UiButtons Held { get; }
        public UiButtons Pressed { get; }
        public UiButtons Released { get; }

        public UiInput(UiButtons held, UiButtons pressed, UiButtons released)
        {
            Held = held;
            Pressed = pressed;
            Released = released;
        }
    }

    public readonly struct InputFrame
    {
        // Diagnostic sample index, NOT the CFG-01 simulation clock or seconds.
        public long SampleTick { get; }
        public InputContext Context { get; }
        public bool Suspended { get; }
        public SlotInput Player1 { get; }
        public SlotInput Player2 { get; }
        public UiInput Ui { get; }

        public InputFrame(long sampleTick, InputContext context, bool suspended,
            SlotInput player1, SlotInput player2, UiInput ui)
        {
            if (sampleTick < 0) throw new ArgumentOutOfRangeException(nameof(sampleTick));
            if (!Enum.IsDefined(typeof(InputContext), context))
                throw new ArgumentOutOfRangeException(nameof(context));
            SampleTick = sampleTick;
            Context = context;
            Suspended = suspended;
            Player1 = player1;
            Player2 = player2;
            Ui = ui;
        }
    }

    public readonly struct FoundationSnapshot
    {
        public long Revision { get; }
        public InputFrame Input { get; }

        public FoundationSnapshot(long revision, InputFrame input)
        {
            if (revision < 0) throw new ArgumentOutOfRangeException(nameof(revision));
            Revision = revision;
            Input = input;
        }
    }

    public interface IInputSource : IDisposable
    {
        InputFrame ReadInputs(long sampleTick);
        void SetContext(InputContext context);
        void Suspend();
        void Resume();
    }

    public interface IFoundationSimulation
    {
        FoundationSnapshot Commit(InputFrame frame);
        FoundationSnapshot ReadSnapshot();
    }
}
