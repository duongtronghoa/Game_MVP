using UnityEngine;
using AlcheBoom.Contracts;

namespace AlcheBoom.Controllers
{
    public class InputLatchBuffer : MonoBehaviour
    {
        [Header("Player Assignment")]
        [SerializeField] private int _playerIndex = 0; // 0 for P1, 1 for P2

        private InputFrame _latchedFrame;

        public InputFrame ConsumeFrame()
        {
            var frame = _latchedFrame;
            // Reset edge-triggered actions
            _latchedFrame.PlantBomb = false;
            _latchedFrame.UseSkill = false;
            _latchedFrame.UseBeltItem = false;
            return frame;
        }

        private void Update()
        {
            PollKeyboard();
        }

        private void PollKeyboard()
        {
            Direction dir = Direction.None;

            if (_playerIndex == 0)
            {
                // Player 1 controls (WASD + Space + E + Q)
                if (Input.GetKey(KeyCode.W)) dir = Direction.Up;
                else if (Input.GetKey(KeyCode.S)) dir = Direction.Down;
                else if (Input.GetKey(KeyCode.A)) dir = Direction.Left;
                else if (Input.GetKey(KeyCode.D)) dir = Direction.Right;

                _latchedFrame.MoveDirection = dir;

                if (Input.GetKeyDown(KeyCode.Space))
                {
                    _latchedFrame.PlantBomb = true;
                }

                if (Input.GetKeyDown(KeyCode.E))
                {
                    _latchedFrame.UseSkill = true;
                }

                if (Input.GetKeyDown(KeyCode.Q))
                {
                    _latchedFrame.UseBeltItem = true;
                }
            }
            else if (_playerIndex == 1)
            {
                // Player 2 controls (Arrow keys + Numpad 0 / Enter + Keypad Enter / Period)
                if (Input.GetKey(KeyCode.UpArrow)) dir = Direction.Up;
                else if (Input.GetKey(KeyCode.DownArrow)) dir = Direction.Down;
                else if (Input.GetKey(KeyCode.LeftArrow)) dir = Direction.Left;
                else if (Input.GetKey(KeyCode.RightArrow)) dir = Direction.Right;

                _latchedFrame.MoveDirection = dir;

                if (Input.GetKeyDown(KeyCode.Keypad0) || Input.GetKeyDown(KeyCode.Return))
                {
                    _latchedFrame.PlantBomb = true;
                }

                if (Input.GetKeyDown(KeyCode.KeypadPlus) || Input.GetKeyDown(KeyCode.RightShift))
                {
                    _latchedFrame.UseSkill = true;
                }

                if (Input.GetKeyDown(KeyCode.KeypadPeriod) || Input.GetKeyDown(KeyCode.RightControl))
                {
                    _latchedFrame.UseBeltItem = true;
                }
            }
        }
    }
}
