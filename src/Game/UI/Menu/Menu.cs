using System;
using Microsoft.Xna.Framework;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class Menu
    {
        private MenuButton[] _buttons;
        protected UI _ui;
        protected Panel _panel;
        private int _selectedIndex = 0;
        private IPlayerInputWrapper[] _inputs;
        protected Action _onEscapePressed;

        public Menu(UI ui)
        {
            _ui = ui;

            _inputs = new IPlayerInputWrapper[5];

            _inputs[0] = new KeyboardInputWrapper();
            _inputs[1] = new GamePadWrapper(PlayerIndex.One);
            _inputs[2] = new GamePadWrapper(PlayerIndex.Two);
            _inputs[3] = new GamePadWrapper(PlayerIndex.Three);
            _inputs[4] = new GamePadWrapper(PlayerIndex.Four);
        }

        public virtual void Initialize(MenuButton[] buttons, Action onEscapePressed)
        {
            _buttons = buttons;
            _onEscapePressed = onEscapePressed;

            int buttonCount = _buttons.Length;

            VerticalStackPanel menu = new()
            {
                Height = UI.BUTTON_HEIGHT * buttonCount,
                Width = UI.BUTTON_HEIGHT * buttonCount,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Border = new SolidBrush(Color.White),
                BorderThickness = UI.BORDER_THICKNESS,
            };

            foreach (var button in _buttons)
            {
                menu.Widgets.Add(button);
            }

            _panel = new();
            _panel.Widgets.Add(menu);
        }

        public void Draw() { }

        public void Update(GameTime gameTime)
        {
            if (_ui.Desktop.Root != _panel)
            {
                _ui.Desktop.Root = _panel;
                _ui.Desktop.Render();
            }

            // Handle navigation
            foreach (var input in _inputs)
            {
                input.Update(gameTime);

                if (input.MenuDownPressed())
                {
                    _selectedIndex = (_selectedIndex + 1) % _buttons.Length;
                }
                if (input.MenuUpPressed())
                {
                    _selectedIndex = (_selectedIndex - 1) % _buttons.Length;
                }
                if (input.MenuSelectPressed())
                {
                    _buttons[_selectedIndex].DoClick();
                }
                if (input.MenuBackPressed()) 
                {
                    _onEscapePressed?.Invoke();
                }
            }
            HighlightSelectedButton();
        }

        private void HighlightSelectedButton()
        {
            for (int i = 0; i < _buttons.Length; i++)
            {
                _buttons[i].Background = i == _selectedIndex
                    ? new SolidBrush(Color.DimGray)
                    : null;
            }
        }
    }
}
