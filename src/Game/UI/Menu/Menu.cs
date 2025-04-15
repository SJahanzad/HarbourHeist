using System;
using Microsoft.Xna.Framework;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class Menu
    {
        protected UI _ui;
        protected Panel _panel;
        protected Action _onEscapePressed;
        private MenuButtonGroup _buttons;

        public Menu(UI ui)
        {
            _ui = ui;
            _panel = new();
        }

        public virtual void Initialize(
            MenuButton[] buttons,
            Action onEscapePressed
        )
        {
            _onEscapePressed = onEscapePressed;

            _buttons = new(_ui, buttons);

            _panel.Widgets.Add(_buttons.Widget);
        }

        public void Draw() { }

        public void Update(GameTime gameTime)
        {
            if (_ui.Desktop.Root != _panel)
            {
                _ui.Desktop.Root = _panel;
            }

            if (AllPlayerInput.MenuBackPressed())
            {
                _onEscapePressed?.Invoke();
            }

            _buttons.Update(gameTime);
        }
    }
}
