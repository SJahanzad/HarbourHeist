using Microsoft.Xna.Framework;
using System;

namespace GameLab
{
    public class AllPlayerInput
    {
        private static IPlayerInputWrapper[] _inputs;

        public static void Initialize(bool rlMode)
        {
            _inputs = new IPlayerInputWrapper[5];

            _inputs[0] = new KeyboardInputWrapper();
            _inputs[1] = new GamePadWrapper(PlayerIndex.One);
            _inputs[2] = new GamePadWrapper(PlayerIndex.Two);
            if(rlMode) {
                _inputs[3] = new BotInputWrapper(PlayerIndex.Three);
                _inputs[4] = new BotInputWrapper(PlayerIndex.Four);
            } else {
                _inputs[3] = new GamePadWrapper(PlayerIndex.Three);
                _inputs[4] = new GamePadWrapper(PlayerIndex.Four);
            }
        }

        public static void AcceptBotResponses(BotResponse botResponse1, BotResponse botResponse2) {
            _inputs[3].UpdateState(botResponse1);
            _inputs[4].UpdateState(botResponse2);
        }

        public static void Update(GameTime gameTime)
        {
            _inputs[0].Update(gameTime);
            _inputs[1].Update(gameTime);
            _inputs[2].Update(gameTime);
            _inputs[3].Update(gameTime);
            _inputs[4].Update(gameTime);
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
        public static bool MenuRightPressed()
        {
            foreach (var input in _inputs)
            {
                if (input.MenuRightPressed())
                {
                    return true;
                }
            }
            return false;
        }
        public static bool MenuLeftPressed()
        {
            foreach (var input in _inputs)
            {
                if (input.MenuLeftPressed())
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

        public static bool SkipIntroPressed()
        {
            foreach (var input in _inputs)
            {
                if (input.SkipIntroPressed())
                {
                    return true;
                }
            }
            return false;
        }
    }
}
