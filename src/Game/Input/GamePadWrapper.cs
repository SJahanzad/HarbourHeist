using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GameLab 
{

    public class GamePadWrapper : IPlayerInputWrapper
    {
        private const Buttons PICK_UP_KEY = Buttons.Y;
        private const Buttons DROP_OFF_KEY = Buttons.A;
        private const Buttons DASH_KEY = Buttons.B;
        private const Buttons INVENTORY_LEFT_KEY = Buttons.LeftShoulder;
        private const Buttons INVENTORY_RIGHT_KEY = Buttons.RightShoulder;
        
        private GamePadState _currentState;
        private GamePadState _oldState;
        private PlayerIndex _playerIndex;

        // Manage rumble
        private float _rumbleStart; 
        private float _rumbleDuration = 0;

        public GamePadWrapper(PlayerIndex playerIndex) 
        {
            _oldState = GamePad.GetState(playerIndex);
            _playerIndex = playerIndex;
        }

        public void Update(GameTime gameTime)
        {
            GamePadState newState = GamePad.GetState(_playerIndex);

            _oldState = _currentState;
            _currentState = newState;

            // Check if rumble should stop
            if (_rumbleDuration > 0)
            {
                if (gameTime.TotalGameTime.TotalSeconds - _rumbleStart > _rumbleDuration)
                {
                    GamePad.SetVibration(_playerIndex, 0.0f, 0.0f);
                    _rumbleDuration = 0;
                }
            }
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

        public bool IsMoving()
        {
            return MovementDirection.Length() > 0.1f;
        }

        public Vector2 LookDirection
        {
            get { return _currentState.ThumbSticks.Right; }
        }

        public bool DropOffPressed()
        {
            return IsButtonPressed(DROP_OFF_KEY);
        }

        public bool DropOffDown()
        {
            return IsButtonDown(DROP_OFF_KEY);
        }

        public bool PickUpPressed()
        {
            return IsButtonPressed(PICK_UP_KEY);
        }

        public bool PickUpDown()
        {
            return IsButtonDown(PICK_UP_KEY);
        }

        public bool DashPressed()
        {
            return IsButtonPressed(DASH_KEY);
        }

        public bool ShowInventoryPressed()
        {
            return IsButtonPressed(INVENTORY_LEFT_KEY) || IsButtonPressed(INVENTORY_RIGHT_KEY);
        }

        public bool InventoryLeftPressed()
        {
            return IsButtonPressed(INVENTORY_LEFT_KEY);
        }

        public bool InventoryRightPressed()
        {
            return IsButtonPressed(INVENTORY_RIGHT_KEY);
        }

        public bool ToggleJoinShipPressed()
        {
            return IsButtonPressed(Buttons.A);
        }

        public bool UsePowerUpPressed()
        {
            return IsButtonPressed(Buttons.LeftTrigger);
        }

        public void Rumble(GameTime gameTime, float duration)
        {
            _rumbleStart = (float) gameTime.TotalGameTime.TotalSeconds;
            _rumbleDuration = duration;
            GamePad.SetVibration(_playerIndex, 1.0f, 1.0f);
        }
    }
}
