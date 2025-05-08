using System;
using Microsoft.Xna.Framework;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.TextureAtlases;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class MenuButtonGroup
    {
        private MenuButton[] _buttons;
        protected UI _ui;
        private int _selectedIndex = 0;
        public Widget Widget { get; private set; }

        public MenuButtonGroup(UI ui, MenuButton[] buttons)
        {
            _ui = ui;
            _buttons = buttons;

            Panel scrollPanel = new()
            {
                Height = UI.BUTTON_HEIGHT * (2+_buttons.Length),
                Width = UI.BUTTON_WIDTH * 2,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Border = new SolidBrush(Color.Transparent),
                BorderThickness = UI.BORDER_THICKNESS,
            };

            scrollPanel.Background = new TextureRegion(Art.MainMenuScroll);

            VerticalStackPanel menuButtons = new()
            {
                Height = UI.BUTTON_HEIGHT * _buttons.Length,
                Width = UI.BUTTON_WIDTH,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Border = new SolidBrush(Color.White),
                BorderThickness = UI.BORDER_THICKNESS,
            };

            foreach (var button in _buttons)
            {
                menuButtons.Widgets.Add(button);
            }

            scrollPanel.Widgets.Add(menuButtons);
            Widget = scrollPanel;
        }

        public void Draw() { }

        public void Update(GameTime gameTime)
        {
            // Handle navigation
            if (AllPlayerInput.MenuDownPressed())
            {
                _selectedIndex = (_selectedIndex + 1) % _buttons.Length;
            }
            if (AllPlayerInput.MenuUpPressed())
            {
                _selectedIndex = (_selectedIndex - 1 + _buttons.Length) % _buttons.Length;
            }
            if (AllPlayerInput.MenuSelectPressed())
            {
                _buttons[_selectedIndex].DoClick();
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
