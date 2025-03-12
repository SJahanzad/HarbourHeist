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
        
        public bool IsButtonPressed(Keys key)
        {
            return _currentState.IsKeyDown(key) && _oldState.IsKeyUp(key);
        }

        public bool DropOffPressed()
        {
            throw new System.NotImplementedException();
        }
        public bool DropOffDown()
        {
            throw new System.NotImplementedException();
        }

        public bool PickUpPressed()
        {
            throw new System.NotImplementedException();
        }
        public bool PickUpDown()
        {
            throw new System.NotImplementedException();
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

        public bool InventoryLeftPressed()
        {
            return IsButtonPressed(Keys.Left);
        }

        public bool InventoryRightPressed()
        {
            return IsButtonPressed(Keys.Right);
        }

        public void Rumble(GameTime gameTime, float duration)
        {

        }
    }
}
