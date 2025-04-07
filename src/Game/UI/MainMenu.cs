using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using FontStashSharp.RichText;
using Myra.Graphics2D;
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

        private KeyboardState _oldKeyboardState;
        private GamePadState[] _oldGamePadStates = new GamePadState[4];


        public MainMenu(GameLabGame game, UI ui)
        {
            Game = game;
            UI = ui;
        }

        public void Initialize()
        {
            int buttonHeight = 100;
            int buttonCount = 3;
            Thickness borderThickness = new Thickness(1);
            int fontSize = 50;

            VerticalStackPanel menu = new()
            {
                Height = buttonHeight * buttonCount,
                Width = buttonHeight * buttonCount,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Border = new SolidBrush(Color.White),
                BorderThickness = borderThickness
            };

            Label startText = new()
            {
                Text = "Start Game",
                Font = UI.FontSystem.GetFont(fontSize),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            Button start = new()
            {
                Height = buttonHeight,
                Border = new SolidBrush(Color.White),
                BorderThickness = borderThickness,
                VerticalAlignment = VerticalAlignment.Stretch,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            Label optionsText = new()
            {
                Text = "Options",
                Font = UI.FontSystem.GetFont(fontSize),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            Button options = new()
            {
                Height = buttonHeight,
                Border = new SolidBrush(Color.White),
                BorderThickness = borderThickness,
                VerticalAlignment = VerticalAlignment.Stretch,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            Label quitText = new()
            {
                Text = "Quit",
                Font = UI.FontSystem.GetFont(fontSize),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            Button quit = new()
            {
                Height = buttonHeight,
                Border = new SolidBrush(Color.White),
                BorderThickness = borderThickness,
                VerticalAlignment = VerticalAlignment.Stretch,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            start.Click += (sender, args) =>
            {
                if (!Game.lobbyDone)
                {
                    Game.GameState = GameState.Lobby;
                    Game.CurrentMapManager.ActivateMap();
                }
                else
                {
                    Game.GameState = GameState.InGame;
                }
            };

            options.Click += (sender, args) =>
            {
                Panel.Widgets.Add(OptionsMenu.Window);
            };

            quit.Click += (sender, args) =>
            {
                Game.Exit();
            };

            start.Content = startText;
            options.Content = optionsText;
            quit.Content = quitText;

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

        public void Update()
        {
            if (UI.Desktop.Root != Panel)
            {
                UI.Desktop.Root = Panel;
                UI.Desktop.Render();
            }

            var currentKeyboard = Keyboard.GetState();

            // Handle keyboard navigation
            if (currentKeyboard.IsKeyDown(Keys.Down) && _oldKeyboardState.IsKeyUp(Keys.Down))
            {
                _selectedIndex = (_selectedIndex + 1) % _menuButtons.Count;
                HighlightSelectedButton();
            }

            if (currentKeyboard.IsKeyDown(Keys.Up) && _oldKeyboardState.IsKeyUp(Keys.Up))
            {
                _selectedIndex = (_selectedIndex - 1 + _menuButtons.Count) % _menuButtons.Count;
                HighlightSelectedButton();
            }

            if (currentKeyboard.IsKeyDown(Keys.Enter) && _oldKeyboardState.IsKeyUp(Keys.Enter))
            {
                _menuButtons[_selectedIndex].DoClick();
            }

            if (currentKeyboard.IsKeyDown(Keys.Escape) && _oldKeyboardState.IsKeyUp(Keys.Escape))
            {
                if (Panel.Widgets.Contains(OptionsMenu.Window))
                {
                    Panel.Widgets.Remove(OptionsMenu.Window);
                }
            }

            _oldKeyboardState = currentKeyboard;

            // Loop over all 4 controllers
            for (int i = 0; i < 4; i++)
            {
                PlayerIndex index = (PlayerIndex)i;
                GamePadState currentPad = GamePad.GetState(index);
                GamePadState oldPad = _oldGamePadStates[i];

                // Navigation: Down
                if (currentPad.DPad.Down == ButtonState.Pressed && oldPad.DPad.Down == ButtonState.Released)
                {
                    _selectedIndex = (_selectedIndex + 1) % _menuButtons.Count;
                    HighlightSelectedButton();
                }

                // Navigation: Up
                if (currentPad.DPad.Up == ButtonState.Pressed && oldPad.DPad.Up == ButtonState.Released)
                {
                    _selectedIndex = (_selectedIndex - 1 + _menuButtons.Count) % _menuButtons.Count;
                    HighlightSelectedButton();
                }

                // Select: A (Xbox) or X (PS)
                if (currentPad.Buttons.A == ButtonState.Pressed && oldPad.Buttons.A == ButtonState.Released)
                {
                    _menuButtons[_selectedIndex].DoClick();
                }

                // Cancel: B (Xbox) or O (PS)
                if (currentPad.Buttons.B == ButtonState.Pressed && oldPad.Buttons.B == ButtonState.Released)
                {
                    if (Panel.Widgets.Contains(OptionsMenu.Window))
                    {
                        Panel.Widgets.Remove(OptionsMenu.Window);
                    }
                }

                // Update only this player's old state
                _oldGamePadStates[i] = currentPad;
            }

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
