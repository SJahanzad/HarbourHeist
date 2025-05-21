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
        public void UpdateState(BotResponse botResponse) {}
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
        
        public Direction GetMovementDirection()
        {
            if(MovementDirection.X == 0 && MovementDirection.Y == 0)
            {
                return Direction.None;
            }
            else if (Math.Abs(MovementDirection.Y) >= Math.Abs(MovementDirection.X))
            {
                if (MovementDirection.Y < 0) return Direction.Up;
                else return Direction.Down;
            }
            else
            {
                if (MovementDirection.X < 0) return Direction.Left;
                else return Direction.Right;
            }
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

        public bool UsePowerUpPressed()
        {
            return IsButtonPressed(Keys.P);
        }

        public void Rumble(GameTime gameTime, float duration)
        {

        }

        public bool MenuUpPressed()
        {
            return IsButtonPressed(Keys.Up);
        }

        public bool MenuDownPressed()
        {
            if(IsButtonPressed(Keys.Down)) {
                Console.WriteLine("Input Received: Down");
                return true;
            }
            return false;
        }

        public bool MenuSelectPressed()
        {
            return IsButtonPressed(Keys.Enter);
        }

        public bool MenuBackPressed()
        {
            return IsButtonPressed(Keys.Escape);
        }

        public bool MenuLeftPressed()
        {
            return IsButtonPressed(Keys.Left);
        }
        public bool MenuRightPressed()
        {
            return IsButtonPressed(Keys.Right);
        }

        public bool SkipIntroPressed()
        {
            return IsButtonPressed(Keys.Space) || IsButtonPressed(Keys.Enter);
        }
    }
}
