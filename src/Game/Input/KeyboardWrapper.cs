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
            this.Update();
        }

        public void Update()
        {
            KeyboardState newState = Keyboard.GetState();

            _oldState = _currentState;
            _currentState = newState;

        }

        public bool DashPressed()
        {
            return IsButtonPressed(Keys.Space);
        }

        public bool ShowInventoryPressed()
        {
            return IsButtonDown(Keys.Tab);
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
            return IsButtonPressed(Keys.LeftShift);
        }

        public void Rumble(GameTime gameTime, float duration)
        {

        }
    }
}
