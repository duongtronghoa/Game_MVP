using System;
using AlcheBoom.Contracts;
using AlcheBoom.Controllers.Input;
using AlcheBoom.Presentation;
using AlcheBoom.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AlcheBoom.Bootstrap
{
    [DisallowMultipleComponent]
    public sealed class FoundationSession : MonoBehaviour
    {
        [SerializeField] private TextAsset bindings;
        [SerializeField] private FoundationDiagnostics diagnostics;
        private IInputSource input;
        private IFoundationSimulation simulation;
        private long sampleTick;
        private bool applicationFocused = true;
        private bool smokeMode;
        private bool smokeReported;
        public string Error { get; private set; }
        public bool IsStarted => input != null;
        public FoundationSnapshot Snapshot => simulation == null ? default : simulation.ReadSnapshot();

        private void OnEnable()
        {
            smokeMode = Array.IndexOf(Environment.GetCommandLineArgs(), "-foundationSmoke") >= 0;
            if (!StartSession(bindings) && smokeMode) Application.Quit(1);
        }

        public bool StartSession(TextAsset source)
        {
            if (IsStarted) return true;
            Error = null;
            try
            {
                if (source == null) throw new InvalidOperationException("Missing generated KB-01 JSON. Run tools/sync-kb01.ps1 and assign Data/FoundationInput.json.");
                if (diagnostics == null) throw new InvalidOperationException("Missing FoundationDiagnostics scene reference.");
                input = new SharedKeyboardInput(source.text, Keyboard.current);
                simulation = new FoundationSimulation();
                sampleTick = 0;
                smokeReported = false;
                diagnostics.Bind(SetContext, ResumeInput);
                diagnostics.Present(simulation.ReadSnapshot());
                Debug.Log("ALCHE_BOOM_FOUNDATION_STARTED", this);
                return true;
            }
            catch (Exception exception)
            {
                StopSession();
                Error = exception.Message;
                if (diagnostics != null) diagnostics.ShowError(Error);
                Debug.LogError("Foundation configuration: " + Error, this);
                return false;
            }
        }

        private void Update()
        {
            if (!IsStarted) return;
            FoundationSnapshot snapshot = simulation.Commit(input.ReadInputs(sampleTick++));
            diagnostics.Present(snapshot);
            if (smokeMode && !smokeReported && snapshot.Revision >= 3)
            {
                smokeReported = true;
                Debug.Log("ALCHE_BOOM_FOUNDATION_SMOKE_OK", this);
                Application.Quit(0);
            }
        }

        public void SetContext(InputContext context)
        {
            if (IsStarted) input.SetContext(context);
        }

        public void HandleFocus(bool focused)
        {
            applicationFocused = focused;
            if (!focused && IsStarted) input.Suspend();
        }

        private void OnApplicationFocus(bool focused) => HandleFocus(focused);
        private void OnApplicationPause(bool paused)
        {
            if (paused && IsStarted) input.Suspend();
        }

        public void ResumeInput()
        {
            if (applicationFocused && IsStarted) input.Resume();
        }

        public void StopSession()
        {
            if (diagnostics != null) diagnostics.Unbind();
            input?.Dispose();
            input = null;
            simulation = null;
        }

        private void OnDisable() => StopSession();
        private void OnDestroy() => StopSession();

        private void OnGUI()
        {
            if (diagnostics == null && !string.IsNullOrEmpty(Error))
                GUI.Label(new Rect(24, 24, Screen.width - 48, 120), "Foundation configuration: " + Error);
        }
    }
}
