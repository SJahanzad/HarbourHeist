using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GameLab
{
    public class KeyboardInputWrapper : IPlayerInputWrapper
    {
        private KeyboardState _currentState;
        private KeyboardState _oldState;

        public bool Connected => true;

        public KeyboardInputWrapper()
        {
            _oldState = Keyboard.GetState();
        }

        public Vector2 MovementDirection
        {
            get
            {
                Vector2 direction = Vector2.Zero;

                if (_currentState.IsKeyDown(Keys.W))
                {
                    direction.Y -= 1;
                }
                if (_currentState.IsKeyDown(Keys.S))
                {
                    direction.Y += 1;
                }
                if (_currentState.IsKeyDown(Keys.A))
                {
                    direction.X -= 1;
                }
                if (_currentState.IsKeyDown(Keys.D))
                {
                    direction.X += 1;
                }

                if (direction != Vector2.Zero)
                    direction.Normalize();

                return direction;
            }
        }
        
        public bool IsMoving()
        {
            return MovementDirection.Length() > 0.1f;
        }

        public bool IsButtonPressed(Keys key)
        {
            return _currentState.IsKeyDown(key) && _oldState.IsKeyUp(key);
        }

        public bool IsButtonDown(Keys key)
        {
            return _currentState.IsKeyDown(key);
        }

        public bool DropOffPressed()
        {
            return IsButtonPressed(Keys.Q);
        }
        public bool DropOffDown()
        {
            return IsButtonDown(Keys.Q);
        }

        public bool PickUpPressed()
        {
            return IsButtonPressed(Keys.E);
        }
        public bool PickUpDown()
        {
            return IsButtonDown(Keys.E);
        }

        public void Update(GameTime gameTime)
        {
            KeyboardState newState = Keyboard.GetState();

            _oldState = _currentState;
            _currentState = newState;
            float curTime = (float) gameTime.TotalGameTime.TotalSeconds;

            // Manage Inventory
            if(InventoryLeftPressed() || InventoryRightPressed())
            {
                _showInventory = true;
                _inventoryStart = curTime;
            }

            // Hide inventory
            if(_showInventory == true)
            {
                if(curTime - _inventoryStart > ConfigurationManager.GetConfig().UI.InventoryOpenDuration)
                {
                    _showInventory = false;
                }
            }

            // Manage PowerUps
            if(UsePowerUpPressed())
            {
                _powerUpStart = curTime;
            }
            if(_inventoryStart != 0)
            {
                if(curTime - _powerUpStart > ConfigurationManager.GetConfig().UI.InventoryOpenDuration)
                {
                    _powerUpStart = 0;
                }
            }
        }

        public bool DashPressed()
        {
            return IsButtonPressed(Keys.Space);
        }

        private float _inventoryStart = 0;
        private bool _showInventory;
        public bool ShowInventory(){
            return _showInventory;
        }
        public bool InventoryLeftPressed()
        {
            return IsButtonPressed(Keys.Left);
        }
        public bool InventoryRightPressed()
        {
            return IsButtonPressed(Keys.Right);
        }

        public bool ToggleJoinShipPressed()
        {
            return IsButtonPressed(Keys.Enter);
        }

        // PowerUp
        private float _powerUpStart = 0;
        public bool ShowPowerUp()
        {
            return _powerUpStart != 0;
        }
        public bool UsePowerUpPressed()
        {
            return IsButtonPressed(Keys.LeftShift);
        }

        public void Rumble(GameTime gameTime, float duration)
        {

        }
    }
}
