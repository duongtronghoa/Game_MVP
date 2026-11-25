using UnityEngine;
using AlcheBoom.Contracts;

namespace AlcheBoom.Presentation
{
    public class DebugHUD : MonoBehaviour
    {
        private ISimulation _sim;
        private bool _showDebug = true;

        public void Bind(ISimulation simulation)
        {
            _sim = simulation;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                _showDebug = !_showDebug;
            }
        }

        private void OnGUI()
        {
            if (!_showDebug || _sim == null) return;

            var snapshot = _sim.CaptureSnapshot();

            GUI.Box(new Rect(10, 10, 320, 220), "<b>Alche-Boom Engine Debug (F1)</b>");
            GUILayout.BeginArea(new Rect(20, 35, 300, 190));

            GUILayout.Label($"Sim Tick: {snapshot.Tick} ({(snapshot.Tick / 60f):F1}s)");
            GUILayout.Label($"Active Bombs: {snapshot.ActiveBombCount}");
            GUILayout.Label($"Status: {(snapshot.IsGameOver ? "GAME OVER (Winner: P" + (snapshot.WinnerActorId + 1) + ")" : "RUNNING")}");

            GUILayout.Space(5);
            for (int i = 0; i < 2; i++)
            {
                ref readonly var actor = ref _sim.GetActor(i);
                if (actor.Kind != ActorKind.None)
                {
                    string status = actor.IsAlive ? $"HP: {actor.HP}/{actor.MaxHP}" : "DEAD";
                    float cdSec = actor.SkillCooldownTicks / 60f;
                    string cdText = cdSec > 0 ? $"CD: {cdSec:F1}s" : "CD: READY";
                    string shield = actor.HasAegisShield ? " [SHIELD]" : "";
                    string sliding = actor.IsSliding ? " [SLIDING]" : "";
                    GUILayout.Label($"<b>P{i + 1} ({actor.Class}):</b> {status} | {cdText}{shield}{sliding}");
                }
            }

            GUILayout.Space(5);
            GUILayout.Label("P1: WASD (Move), Space (Bomb), E (Skill)");
            GUILayout.Label("P2: Arrows (Move), Enter/Num0 (Bomb), Num+ (Skill)");

            GUILayout.EndArea();
        }
    }
}
