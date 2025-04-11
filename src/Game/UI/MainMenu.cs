using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class MainMenu
    {
        private GameLabGame Game { get; set; }
        private UI UI { get; set; }
        public Panel Panel { get; set; }
        private OptionsMenu OptionsMenu { get; set; }

        private List<Button> _menuButtons;
        private int _selectedIndex = 0;

        private IPlayerInputWrapper[] _inputs;

        public MainMenu(GameLabGame game, UI ui)
        {
            Game = game;
            UI = ui;
            _inputs = new IPlayerInputWrapper[5];

            _inputs[0] = new KeyboardInputWrapper();
            _inputs[1] = new GamePadWrapper(PlayerIndex.One);
            _inputs[2] = new GamePadWrapper(PlayerIndex.Two);
            _inputs[3] = new GamePadWrapper(PlayerIndex.Three);
            _inputs[4] = new GamePadWrapper(PlayerIndex.Four);
        }

        public void Initialize()
        {
            int buttonCount = 3;

            VerticalStackPanel menu = new()
            {
                Height = UI.BUTTON_HEIGHT * buttonCount,
                Width = UI.BUTTON_HEIGHT * buttonCount,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Border = new SolidBrush(Color.White),
                BorderThickness = UI.BORDER_THICKNESS,
            };

            MenuButton start = new(
                "Start game",
                UI,
                (sender, args) => {
                    Game.EnterLobby();
                }
            );

            MenuButton options = new(
                "Options",
                UI,
                (sender, args) =>
                {
                    Panel.Widgets.Add(OptionsMenu.Window);
                }
            );

            MenuButton quit = new(
                "Quit",
                UI,
                (sender, args) =>
                {
                    Game.Exit();
                }
            );

            menu.Widgets.Add(start);
            menu.Widgets.Add(options);
            menu.Widgets.Add(quit);

            _menuButtons = new List<Button> { start, options, quit };
            HighlightSelectedButton();

            Panel = new();
            Panel.Widgets.Add(menu);

            OptionsMenu = new OptionsMenu(UI);
            OptionsMenu.Initialize();
        }

        public void Draw() { }

        public void Update(GameTime gameTime)
        {
            if (UI.Desktop.Root != Panel)
            {
                UI.Desktop.Root = Panel;
                UI.Desktop.Render();
            }

            // Handle navigation
            foreach (var input in _inputs)
            {
                input.Update(gameTime);

                if (input.MenuDownPressed())
                {
                    _selectedIndex = (_selectedIndex + 1) % _menuButtons.Count;
                }
                if (input.MenuUpPressed())
                {
                    _selectedIndex = (_selectedIndex - 1) % _menuButtons.Count;
                }
                if (input.MenuSelectPressed())
                {
                    _menuButtons[_selectedIndex].DoClick();
                }
                if (input.MenuBackPressed()) 
                {
                    if (Panel.Widgets.Contains(OptionsMenu.Window))
                    {
                        Panel.Widgets.Remove(OptionsMenu.Window);
                    }
                }
            }
            HighlightSelectedButton();
        }

        private void HighlightSelectedButton()
        {
            for (int i = 0; i < _menuButtons.Count; i++)
            {
                _menuButtons[i].Background = i == _selectedIndex
                    ? new SolidBrush(Color.DimGray)
                    : null;
            }
        }
    }
}
