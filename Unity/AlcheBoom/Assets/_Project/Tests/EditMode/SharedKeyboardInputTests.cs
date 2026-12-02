using System;
using System.Collections.Generic;
using System.IO;
using AlcheBoom.Contracts;
using AlcheBoom.Controllers.Input;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

namespace AlcheBoom.Tests.EditMode
{
    public sealed class SharedKeyboardInputTests
    {
        private Keyboard keyboard;
        private Keyboard previousKeyboard;
        private SharedKeyboardInput input;
        private InputActionAsset source;
        private string json;

        [SetUp]
        public void SetUp()
        {
            previousKeyboard = Keyboard.current;
            keyboard = InputSystem.AddDevice<Keyboard>();
            json = File.ReadAllText(Path.Combine(Application.dataPath, "_Project/Data/FoundationInput.json"));
            source = InputActionAsset.FromJson(json);
            source.devices = new[] { keyboard };
            input = new SharedKeyboardInput(json, keyboard);
        }

        [TearDown]
        public void TearDown()
        {
            input?.Dispose();
            if (source != null) UnityEngine.Object.DestroyImmediate(source);
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            if (previousKeyboard != null && previousKeyboard.added) previousKeyboard.MakeCurrent();
        }

        // Test stimuli resolve keys from KB-01's generated asset, not another key matrix.
        private void State(params string[] actionPaths)
        {
            var keys = new List<Key>();
            foreach (string path in actionPaths)
            {
                InputAction action = source.FindAction(path, true);
                foreach (InputBinding binding in action.bindings)
                {
                    var control = InputControlPath.TryFindControl<KeyControl>(keyboard, binding.effectivePath);
                    Assert.That(control, Is.Not.Null, binding.effectivePath);
                    keys.Add(control.keyCode);
                    break;
                }
            }
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys.ToArray()));
            InputSystem.Update();
        }

        [Test]
        public void OneKeyboardRoutesBothSlotsAndPreservesPressHoldRelease()
        {
            State("Gameplay/P1.Up", "Gameplay/P1.Primary", "Gameplay/P2.Left", "Gameplay/P2.Primary");
            InputFrame first = input.ReadInputs(0);
            Assert.That(first.Player1.Held, Is.EqualTo(InputButtons.Up | InputButtons.Primary));
            Assert.That(first.Player2.Held, Is.EqualTo(InputButtons.Left | InputButtons.Primary));
            Assert.That(first.Player1.Pressed, Is.EqualTo(first.Player1.Held));
            Assert.That(first.Player2.Pressed, Is.EqualTo(first.Player2.Held));
            InputFrame hold = input.ReadInputs(1);
            Assert.That(hold.Player1.Pressed | hold.Player2.Pressed, Is.EqualTo(InputButtons.None));
            State();
            InputFrame release = input.ReadInputs(2);
            Assert.That(release.Player1.Released, Is.EqualTo(first.Player1.Held));
            Assert.That(release.Player2.Released, Is.EqualTo(first.Player2.Held));
            Assert.That(release.Player1.Held | release.Player2.Held, Is.EqualTo(InputButtons.None));
        }

        [Test]
        public void ShortTapAndOpposingDirectionsRemainRawIntents()
        {
            State("Gameplay/P1.Primary");
            State();
            InputFrame tap = input.ReadInputs(0);
            Assert.That(tap.Player1.Pressed, Is.EqualTo(InputButtons.Primary));
            Assert.That(tap.Player1.Released, Is.EqualTo(InputButtons.Primary));
            Assert.That(tap.Player1.Held, Is.EqualTo(InputButtons.None));
            State("Gameplay/P1.Up", "Gameplay/P1.Down");
            Assert.That(input.ReadInputs(1).Player1.Held, Is.EqualTo(InputButtons.Up | InputButtons.Down));
        }

        [Test]
        public void ContextChangeClearsEdgesAndSuppressesAlreadyHeldKey()
        {
            State("Gameplay/P1.Up", "Gameplay/P1.Primary");
            input.SetContext(InputContext.Menu);
            InputSystem.Update();
            InputFrame menu = input.ReadInputs(0);
            Assert.That(menu.Player1.Held | menu.Player1.Pressed, Is.EqualTo(InputButtons.None));
            Assert.That(menu.Ui.Held | menu.Ui.Pressed, Is.EqualTo(UiButtons.None));
            State();
            State("Menu/UI.Confirm");
            Assert.That(input.ReadInputs(1).Ui.Pressed, Is.EqualTo(UiButtons.Confirm));
            input.SetContext(InputContext.Results);
            State();
            State("Results/UI.Replay");
            Assert.That(input.ReadInputs(2).Ui.Pressed, Is.EqualTo(UiButtons.Replay));
            input.SetContext(InputContext.Gameplay);
            State();
            State("Results/UI.Replay", "Menu/UI.Confirm");
            Assert.That(input.ReadInputs(3).Ui.Pressed, Is.EqualTo(UiButtons.None));
        }

        [Test]
        public void SuspendRequiresExplicitResumeAndFreshKeyPress()
        {
            State("Gameplay/P1.Up", "Gameplay/P2.Primary");
            input.Suspend();
            InputFrame lost = input.ReadInputs(0);
            Assert.That(lost.Suspended, Is.True);
            Assert.That(lost.Player1.Held | lost.Player2.Held | lost.Player1.Pressed, Is.EqualTo(InputButtons.None));
            input.Resume();
            InputSystem.Update();
            Assert.That(input.ReadInputs(1).Player1.Pressed, Is.EqualTo(InputButtons.None));
            State();
            State("Gameplay/P1.Up", "Gameplay/P2.Primary");
            InputFrame resumed = input.ReadInputs(2);
            Assert.That(resumed.Suspended, Is.False);
            Assert.That(resumed.Player1.Pressed, Is.EqualTo(InputButtons.Up));
            Assert.That(resumed.Player2.Pressed, Is.EqualTo(InputButtons.Primary));
        }

        [Test]
        public void TwentyDisposalsLeaveNoOldSourceAndDeviceLossSuspends()
        {
            for (int i = 0; i < 20; i++)
            {
                SharedKeyboardInput old = input;
                old.Dispose();
                old.Dispose();
                input = new SharedKeyboardInput(json, keyboard);
                Assert.Throws<ObjectDisposedException>(() => old.ReadInputs(0));
                State();
                State("Gameplay/P1.Primary");
                Assert.That(input.ReadInputs(i).Player1.Pressed, Is.EqualTo(InputButtons.Primary));
            }
            InputSystem.RemoveDevice(keyboard);
            Assert.That(input.ReadInputs(21).Suspended, Is.True);
            Assert.That(input.ReadInputs(22).Player1.Held, Is.EqualTo(InputButtons.None));
        }

        [Test]
        public void UnknownKeyBindingIsRejectedBeforeInputStarts()
        {
            string originalPath = source.FindAction("Gameplay/P1.Up", true).bindings[0].path;
            string invalidJson = json.Replace(originalPath, "<Keyboard>/missingKey");
            ArgumentException error = Assert.Throws<ArgumentException>(() => new SharedKeyboardInput(invalidJson, keyboard));
            Assert.That(error.Message, Does.Contain("unknown keyboard control"));
        }

        [Test]
        public void MissingActionMapIsConfigurationError()
        {
            Assert.Throws<ArgumentException>(() => new SharedKeyboardInput("{\"name\":\"Invalid\",\"maps\":[]}", keyboard));
        }
    }
}
