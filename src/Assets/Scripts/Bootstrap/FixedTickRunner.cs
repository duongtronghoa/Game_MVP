using UnityEngine;
using AlcheBoom.Contracts;

namespace AlcheBoom.Bootstrap
{
    public class FixedTickRunner : MonoBehaviour
    {
        private ISimulation _sim;
        private float _accumulator;

        public void Bind(ISimulation simulation)
        {
            _sim = simulation;
            _accumulator = 0f;
        }

        private void Update()
        {
            if (_sim == null) return;

            // Maximum frame delta clamp to prevent spiral of death
            float dt = Mathf.Min(Time.deltaTime, 0.25f);
            _accumulator += dt;

            while (_accumulator >= GameConstants.FixedDeltaTime)
            {
                _accumulator -= GameConstants.FixedDeltaTime;
                _sim.Step();
            }
        }
    }
}

