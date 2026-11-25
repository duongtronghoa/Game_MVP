using UnityEngine;
using AlcheBoom.Contracts;
using AlcheBoom.Simulation;
using AlcheBoom.Controllers;
using AlcheBoom.Presentation;

namespace AlcheBoom.Bootstrap
{
    [DefaultExecutionOrder(-100)]
    public class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBootstrap()
        {
            if (FindAnyObjectByType<GameBootstrap>() == null)
            {
                var go = new GameObject("[GameBootstrap]");
                go.AddComponent<GameBootstrap>();
                DontDestroyOnLoad(go);
            }
        }

        [Header("Simulation Configuration")]
        [SerializeField] private int _gridWidth = GameConstants.GridWidth;
        [SerializeField] private int _gridHeight = GameConstants.GridHeight;

        private ISimulation _simulation;
        private InputLatchBuffer _p1Input;
        private InputLatchBuffer _p2Input;
        private FixedTickRunner _runner;
        private SimulationView _view;
        private DebugHUD _debugHud;

        private void Awake()
        {
            InitializeEngine();
        }

        private void InitializeEngine()
        {
            // 1. Instantiate pure deterministic simulation
            _simulation = new SimulationWorld(_gridWidth, _gridHeight);

            // 2. Setup Camera
            SetupCamera();

            // 3. Setup Input controllers
            SetupControllers();

            // 4. Setup Presentation & HUD
            SetupPresentation();

            // 5. Setup Deterministic 60Hz Runner
            _runner = gameObject.AddComponent<FixedTickRunner>();
            _runner.Bind(_simulation);
        }

        private void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                cam = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
            }

            cam.orthographic = true;
            cam.orthographicSize = 8f;
            cam.transform.position = new Vector3(0, 0, -10f);
            cam.transform.rotation = Quaternion.identity;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 100f;
            cam.backgroundColor = new Color(0.08f, 0.08f, 0.12f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
        }

        private void SetupControllers()
        {
            var p1Go = new GameObject("Controller_P1");
            p1Go.transform.SetParent(transform);
            _p1Input = p1Go.AddComponent<InputLatchBuffer>();
            // Player index 0 by default

            var p2Go = new GameObject("Controller_P2");
            p2Go.transform.SetParent(transform);
            _p2Input = p2Go.AddComponent<InputLatchBuffer>();
            // Use reflection or serialized field setting for player 2 index
            var field = typeof(InputLatchBuffer).GetField("_playerIndex", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null) field.SetValue(_p2Input, 1);
        }

        private void SetupPresentation()
        {
            _view = gameObject.AddComponent<SimulationView>();
            _view.Bind(_simulation);

            _debugHud = gameObject.AddComponent<DebugHUD>();
            _debugHud.Bind(_simulation);
        }

        private void Update()
        {
            if (_simulation == null) return;

            // Pump latched inputs from controllers into deterministic simulation
            if (_p1Input != null)
            {
                _simulation.SetInput(0, _p1Input.ConsumeFrame());
            }

            if (_p2Input != null)
            {
                _simulation.SetInput(1, _p2Input.ConsumeFrame());
            }
        }
    }
}

