using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GameLab 
{

    public class GamePadWrapper : IPlayerInputWrapper
    {
        private GamePadState _currentState;
        private GamePadState _oldState;
        private PlayerIndex _playerIndex;

        public GamePadWrapper(PlayerIndex playerIndex) 
        {
            _oldState = GamePad.GetState(playerIndex);
            _playerIndex = playerIndex;
        }

        public void Update()
        {
            GamePadState newState = GamePad.GetState(_playerIndex);

            _oldState = _currentState;
            _currentState = newState;
        }

        public bool Connected
        {
            get { return _currentState.IsConnected; }
        }

        public bool IsButtonDown(Buttons button)
        {
            return _currentState.IsButtonDown(button);
        }
        
        public bool IsButtonPressed(Buttons button)
        {
            return _currentState.IsButtonDown(button) && _oldState.IsButtonUp(button);
        }

        public Vector2 MovementDirection
        {
            get { 
                return new Vector2(
                    _currentState.ThumbSticks.Left.X,
                    -_currentState.ThumbSticks.Left.Y
                );
            }
        }

        public Vector2 LookDirection
        {
            get { return _currentState.ThumbSticks.Right; }
        }

        public bool DropOffPressed()
        {
            return IsButtonPressed(Buttons.A);
        }

        public bool PickUpPressed()
        {
            return IsButtonPressed(Buttons.Y);
        }

        public void Vibrate()
        {
            GamePad.SetVibration(_playerIndex, 1.0f, 1.0f);
        }

        public bool DashPressed()
        {
            return IsButtonPressed(Buttons.B);
        }

        public bool InventoryLeftPressed()
        {
            return IsButtonPressed(Buttons.LeftShoulder);
        }

        public bool InventoryRightPressed()
        {
            return IsButtonPressed(Buttons.RightShoulder);
        }
    }
}
