using System;
using System.Collections.Generic;
using AlcheBoom.Contracts;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;

namespace AlcheBoom.Controllers.Input
{
    public sealed class SharedKeyboardInput : IInputSource
    {
        private readonly InputActionAsset actions;
        private readonly Keyboard keyboard;
        private readonly HashSet<InputAction> suppressed = new HashSet<InputAction>();
        private readonly Dictionary<InputAction, bool> held = new Dictionary<InputAction, bool>();
        private readonly HashSet<InputAction> pressed = new HashSet<InputAction>();
        private readonly HashSet<InputAction> released = new HashSet<InputAction>();
        private InputContext context;
        private bool suspended;
        private bool disposed;

        // Both slots intentionally share this one keyboard. No PlayerInput/device pairing.
        public SharedKeyboardInput(string bindingJson, Keyboard keyboard)
        {
            this.keyboard = keyboard ?? throw new ArgumentNullException(nameof(keyboard), "Keyboard unavailable. Connect one and restart the sandbox.");
            actions = InputActionAsset.FromJson(bindingJson);
            try
            {
                actions.devices = new ReadOnlyArray<InputDevice>(new InputDevice[] { keyboard });
                ValidateMaps();
                foreach (InputAction action in actions)
                {
                    action.wantsInitialStateCheck = true;
                    held.Add(action, false);
                    action.performed += OnPerformed;
                    action.canceled += OnCanceled;
                }
                InputSystem.onDeviceChange += OnDeviceChange;
                SetContext(InputContext.Gameplay);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        private void ValidateMaps()
        {
            foreach (InputContext value in Enum.GetValues(typeof(InputContext)))
                actions.FindActionMap(value.ToString(), true);
            foreach (int slot in new[] { 1, 2 })
                foreach (InputButtons button in new[] { InputButtons.Up, InputButtons.Left, InputButtons.Down, InputButtons.Right, InputButtons.Primary })
                    actions.FindActionMap("Gameplay", true).FindAction($"P{slot}.{button}", true);
            foreach (string map in new[] { "Menu", "Results" })
                foreach (string button in new[] { "Up", "Left", "Down", "Right", "Confirm", "Back" })
                    actions.FindActionMap(map, true).FindAction($"UI.{button}", true);
            actions.FindActionMap("Gameplay", true).FindAction("UI.Back", true);
            actions.FindActionMap("Results", true).FindAction("UI.Replay", true);
            actions.FindActionMap("Menu", true).FindAction("UI.Quit", true);
            foreach (InputAction action in actions)
            {
                if (action.type != InputActionType.Button || action.bindings.Count == 0)
                    throw new ArgumentException($"KB-01 action {action.name} needs a Button keyboard binding.");
                foreach (InputBinding binding in action.bindings)
                {
                    if (string.IsNullOrEmpty(binding.path) || !binding.path.StartsWith("<Keyboard>/", StringComparison.Ordinal))
                        throw new ArgumentException($"KB-01 action {action.name} must bind to Keyboard only.");
                    if (InputControlPath.TryFindControl<KeyControl>(keyboard, binding.path) == null)
                        throw new ArgumentException($"KB-01 action {action.name}: unknown keyboard control '{binding.path}'. Regenerate bindings from GDD 9.3.");
                }
            }
        }

        public void SetContext(InputContext value)
        {
            ThrowIfDisposed();
            if (!Enum.IsDefined(typeof(InputContext), value)) throw new ArgumentOutOfRangeException(nameof(value));
            actions.Disable();
            ClearHeld();
            context = value;
            if (!suspended) EnableContext();
        }

        private void EnableContext()
        {
            InputActionMap map = actions.FindActionMap(context.ToString(), true);
            // Re-enable must not turn a key held across focus/context into a fresh press.
            foreach (InputAction action in map.actions)
                foreach (InputControl control in action.controls)
                    if (control is ButtonControl button && button.isPressed) suppressed.Add(action);
            map.Enable();
        }

        public void Suspend()
        {
            ThrowIfDisposed();
            suspended = true;
            actions.Disable();
            ClearHeld();
        }

        public void Resume()
        {
            ThrowIfDisposed();
            if (!suspended || !keyboard.added) return;
            ClearHeld();
            suspended = false;
            EnableContext();
        }

        public InputFrame ReadInputs(long sampleTick)
        {
            ThrowIfDisposed();
            SlotInput player1 = ReadSlot(1);
            SlotInput player2 = ReadSlot(2);
            UiButtons uiHeld = 0, uiPressed = 0, uiReleased = 0;
            foreach (InputAction action in actions.FindActionMap(context.ToString(), true).actions)
            {
                if (!action.name.StartsWith("UI.", StringComparison.Ordinal)) continue;
                UiButtons flag = (UiButtons)Enum.Parse(typeof(UiButtons), action.name.Substring(3));
                if (held[action]) uiHeld |= flag;
                if (pressed.Contains(action)) uiPressed |= flag;
                if (released.Contains(action)) uiReleased |= flag;
            }
            InputFrame frame = new InputFrame(sampleTick, context, suspended, player1, player2,
                new UiInput(uiHeld, uiPressed, uiReleased));
            pressed.Clear();
            released.Clear();
            return frame;
        }

        private SlotInput ReadSlot(int slot)
        {
            InputButtons currentHeld = 0, currentPressed = 0, currentReleased = 0;
            if (context != InputContext.Gameplay) return default;
            foreach (InputAction action in actions.FindActionMap("Gameplay", true).actions)
            {
                string prefix = $"P{slot}.";
                if (!action.name.StartsWith(prefix, StringComparison.Ordinal)) continue;
                InputButtons flag = (InputButtons)Enum.Parse(typeof(InputButtons), action.name.Substring(prefix.Length));
                if (held[action]) currentHeld |= flag;
                if (pressed.Contains(action)) currentPressed |= flag;
                if (released.Contains(action)) currentReleased |= flag;
            }
            return new SlotInput(currentHeld, currentPressed, currentReleased);
        }

        private void OnPerformed(InputAction.CallbackContext callback)
        {
            InputAction action = callback.action;
            if (suspended || suppressed.Contains(action)) return;
            if (!held[action]) pressed.Add(action);
            held[action] = true;
        }

        private void OnCanceled(InputAction.CallbackContext callback)
        {
            InputAction action = callback.action;
            if (suppressed.Remove(action)) return;
            if (held[action]) released.Add(action);
            held[action] = false;
        }

        private void OnDeviceChange(InputDevice device, InputDeviceChange change)
        {
            if (device == keyboard && (change == InputDeviceChange.Removed || change == InputDeviceChange.Disconnected || change == InputDeviceChange.Disabled)) Suspend();
        }

        private void ClearHeld()
        {
            pressed.Clear();
            released.Clear();
            suppressed.Clear();
            foreach (InputAction action in actions) held[action] = false;
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            InputSystem.onDeviceChange -= OnDeviceChange;
            foreach (InputAction action in actions)
            {
                action.performed -= OnPerformed;
                action.canceled -= OnCanceled;
            }
            actions.Disable();
            if (UnityEngine.Application.isPlaying) UnityEngine.Object.Destroy(actions);
            else UnityEngine.Object.DestroyImmediate(actions);
        }

        private void ThrowIfDisposed()
        {
            if (disposed) throw new ObjectDisposedException(nameof(SharedKeyboardInput));
        }
    }
}
