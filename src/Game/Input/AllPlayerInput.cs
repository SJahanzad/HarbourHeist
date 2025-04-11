using Microsoft.Xna.Framework;

namespace GameLab
{
    public class AllPlayerInput
    {
        private static IPlayerInputWrapper[] _inputs;

        public static void Initialize()
        {
            _inputs = new IPlayerInputWrapper[5];

            _inputs[0] = new KeyboardInputWrapper();
            _inputs[1] = new GamePadWrapper(PlayerIndex.One);
            _inputs[2] = new GamePadWrapper(PlayerIndex.Two);
            _inputs[3] = new GamePadWrapper(PlayerIndex.Three);
            _inputs[4] = new GamePadWrapper(PlayerIndex.Four);
        }

        public static void Update(GameTime gameTime)
        {
            foreach (var input in _inputs)
            {
                input.Update(gameTime);
            }
        }

        public static bool MenuUpPressed()
        {
            foreach (var input in _inputs)
            {
                if (input.MenuUpPressed())
                {
                    return true;
                }
            }
            return false;
        }

        public static bool MenuDownPressed()
        {
            foreach (var input in _inputs)
            {
                if (input.MenuDownPressed())
                {
                    return true;
                }
            }
            return false;
        }

        public static bool MenuSelectPressed()
        {
            foreach (var input in _inputs)
            {
                if (input.MenuSelectPressed())
                {
                    return true;
                }
            }
            return false;
        }

        public static bool MenuBackPressed()
        {
            foreach (var input in _inputs)
            {
                if (input.MenuBackPressed())
                {
                    return true;
                }
            }
            return false;
        }
    }
}
