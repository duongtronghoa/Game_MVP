using System;
using AlcheBoom.Contracts;
using UnityEngine;

namespace AlcheBoom.Presentation
{
    public sealed class FoundationDiagnostics : MonoBehaviour
    {
        private FoundationSnapshot snapshot;
        private Action<InputContext> changeContext;
        private Action resume;
        private string error;
        private string lastPlayer1Edge = "none";
        private string lastPlayer2Edge = "none";
        private string lastUiEdge = "none";
        private int player1Presses;
        private int player2Presses;

        public void Bind(Action<InputContext> onContext, Action onResume)
        {
            Unbind();
            changeContext = onContext;
            resume = onResume;
            error = null;
        }

        public void Unbind()
        {
            changeContext = null;
            resume = null;
            snapshot = default;
            lastPlayer1Edge = lastPlayer2Edge = lastUiEdge = "none";
            player1Presses = player2Presses = 0;
        }

        public void ShowError(string message) { error = message; }

        public void Present(FoundationSnapshot value)
        {
            snapshot = value;
            InputFrame frame = value.Input;
            if (frame.Player1.Pressed != 0 || frame.Player1.Released != 0)
                lastPlayer1Edge = $"sample {frame.SampleTick}: press={frame.Player1.Pressed}, release={frame.Player1.Released}";
            if (frame.Player2.Pressed != 0 || frame.Player2.Released != 0)
                lastPlayer2Edge = $"sample {frame.SampleTick}: press={frame.Player2.Pressed}, release={frame.Player2.Released}";
            if (frame.Ui.Pressed != 0 || frame.Ui.Released != 0)
                lastUiEdge = $"sample {frame.SampleTick}: press={frame.Ui.Pressed}, release={frame.Ui.Released}";
            if ((frame.Player1.Pressed & InputButtons.Primary) != 0) player1Presses++;
            if ((frame.Player2.Pressed & InputButtons.Primary) != 0) player2Presses++;
        }

        private void OnGUI()
        {
            GUI.skin.label.fontSize = 18;
            GUI.skin.button.fontSize = 18;
            GUILayout.BeginArea(new Rect(24, 24, Mathf.Max(320, Screen.width - 48), Screen.height - 48));
            GUILayout.Label("ALCHE-BOOM | FOUNDATION SANDBOX");
            GUILayout.Label("Boot ready - input diagnostic only. No gameplay simulation.");
            GUILayout.Label("Bindings generated from GDD 9.3 / KB-01. Action keys: PROPOSED.");
            GUILayout.Label("Physical keyboard ghosting/rollover: NOT TESTED.");
            if (!string.IsNullOrEmpty(error))
            {
                GUILayout.Space(16);
                GUILayout.Label("Configuration error: " + error);
                GUILayout.Label("Fix the scene references/generated KB-01 data, then restart Play mode.");
            }
            else if (changeContext != null)
            {
                GUILayout.Space(16);
                GUILayout.Label($"Context: {snapshot.Input.Context} | Suspended: {snapshot.Input.Suspended} | Revision: {snapshot.Revision}");
                GUILayout.BeginHorizontal();
                foreach (InputContext context in Enum.GetValues(typeof(InputContext)))
                    if (GUILayout.Button(context.ToString(), GUILayout.Width(150))) changeContext(context);
                if (GUILayout.Button("Resume input", GUILayout.Width(180))) resume();
                GUILayout.EndHorizontal();
                GUILayout.Space(12);
                DrawSlot("Player 1", snapshot.Input.Player1, lastPlayer1Edge, player1Presses);
                DrawSlot("Player 2", snapshot.Input.Player2, lastPlayer2Edge, player2Presses);
                GUILayout.Label($"UI held: {snapshot.Input.Ui.Held} | last edge: {lastUiEdge}");
                GUILayout.Space(16);
                GUILayout.Label("Both slots share one Keyboard. Raw directions may include opposing keys.");
                GUILayout.Label("After focus loss: input stays suspended until Resume; release held keys before retry.");
            }
            GUILayout.EndArea();
        }

        private static void DrawSlot(string label, SlotInput input, string edge, int primaryPresses)
        {
            GUILayout.Label($"{label} | held: {input.Held} | primary press count: {primaryPresses}");
            GUILayout.Label("Last edge: " + edge);
        }
    }
}
