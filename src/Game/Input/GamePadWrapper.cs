using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GameLab 
{

    public class GamePadWrapper : IPlayerInputWrapper
    {
        // Key mapping
        private const Buttons PICK_UP_KEY = Buttons.A;
        private const Buttons DROP_OFF_KEY = Buttons.B;
        private const Buttons DASH_KEY = Buttons.RightTrigger;
        private const Buttons INVENTORY_LEFT_KEY = Buttons.LeftShoulder;
        private const Buttons INVENTORY_RIGHT_KEY = Buttons.RightShoulder;
        private const Buttons TOGGLE_JOIN_SHIP_KEY = Buttons.A;
        private const Buttons USE_POWER_UP_KEY = Buttons.LeftTrigger;
        
        // State variables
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
            float curTime = (float) gameTime.TotalGameTime.TotalSeconds;

            // Check if rumble should stop
            if (_rumbleDuration > 0)
            {
                if (gameTime.TotalGameTime.TotalSeconds - _rumbleStart > _rumbleDuration)
                {
                    GamePad.SetVibration(_playerIndex, 0.0f, 0.0f);
                    _rumbleDuration = 0;
                }
            }

            // Manage Inventory
            if(InventoryLeftPressed() || InventoryRightPressed())
            {
                _showInventory = true;
                _inventoryStart = curTime;
            }
            if (_showInventory == true)
            {
                if (curTime - _inventoryStart > ConfigurationManager.GetConfig().UI.InventoryOpenDuration)
                {
                    _inventoryStart = 0;
                    _showInventory = false;
                }
            }

            // Manage PowerUps
            if(UsePowerUpPressed())
            {
                _powerUpStart = curTime;
            }
            if(_powerUpStart != 0)
            {
                if(curTime - _powerUpStart > ConfigurationManager.GetConfig().UI.InventoryOpenDuration)
                {
                    _powerUpStart = 0;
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

        //Movement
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
        public bool DashPressed()
        {
            return IsButtonPressed(DASH_KEY);
        }
        // Unused for now
        public Vector2 LookDirection
        {
            get { return _currentState.ThumbSticks.Right; }
        }

        // Item dropoff and pickup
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

        // Inventory
        private float _inventoryStart = 0;
        private bool _showInventory = false;
        public bool ShowInventory()
        {
            return _showInventory;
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
            return IsButtonPressed(TOGGLE_JOIN_SHIP_KEY);
        }

        private float _powerUpStart = 0;
        public bool ShowPowerUp()
        {
            return _powerUpStart != 0;
        }
        public bool UsePowerUpPressed()
        {
            return IsButtonPressed(USE_POWER_UP_KEY);
        }

        public void Rumble(GameTime gameTime, float duration)
        {
            _rumbleStart = (float) gameTime.TotalGameTime.TotalSeconds;
            _rumbleDuration = duration;
            GamePad.SetVibration(_playerIndex, 1.0f, 1.0f);
        }
    }
}
