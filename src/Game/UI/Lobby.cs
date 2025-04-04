using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class Lobby
    {
        private GameLabGame Game { get; set; }
        private UI UI { get; set; }
        private Panel Panel { get; set; }
        private Button StartButton { get; set; }

        // input state tracking
        private KeyboardState _oldKeyboardState;
        private GamePadState[] _oldGamePadStates = new GamePadState[4];
        private bool _isSelected = false;

        public Lobby(GameLabGame game, UI ui)
        {
            Game = game;
            UI = ui;
        }

        public void Initialize()
        {
            int buttonHeight = 50;
            int buttonWidth = 300;
            Thickness borderThickness = new Thickness(1);

            VerticalStackPanel menu = new()
            {
                Height = buttonHeight,
                Width = buttonWidth,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Border = new SolidBrush(Color.White),
                BorderThickness = borderThickness,
            };

            Label buttonText = new()
            {
                Font = UI.FontSystem.GetFont(50),
                Text = "Begin Game",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            StartButton = new Button
            {
                Content = buttonText,
                Height = buttonHeight,
                Width = buttonWidth,
                Border = new SolidBrush(Color.White),
                BorderThickness = borderThickness,
                VerticalAlignment = VerticalAlignment.Stretch,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            StartButton.Click += (sender, args) =>
            {
                Game.lobbyDone = true;
                Game.GameState = GameState.InGame;
                Game.CurrentMapManager.ActivateMap();
                Game.ClearPlayerInventory(); 
            };

            menu.Widgets.Add(StartButton);
            Panel = new Panel();
            Panel.Widgets.Add(menu);
        }

        public void Draw()
        {
            // nothing to draw manually
        }

        public void Update()
        {
            if (UI.Desktop.Root != Panel)
            {
                UI.Desktop.Root = Panel;
            }

            var currentKeyboard = Keyboard.GetState();

            // Handle UP/DOWN from keyboard
            if ((currentKeyboard.IsKeyDown(Keys.Down) && _oldKeyboardState.IsKeyUp(Keys.Down)) ||
                (currentKeyboard.IsKeyDown(Keys.Up) && _oldKeyboardState.IsKeyUp(Keys.Up)))
            {
                _isSelected = !_isSelected;
                HighlightButton();
            }

            // Handle controller inputs for all players
            for (int i = 0; i < 4; i++)
            {
                PlayerIndex playerIndex = (PlayerIndex)i;
                GamePadState currentPad = GamePad.GetState(playerIndex);

                // Navigation
                if ((currentPad.DPad.Down == ButtonState.Pressed && _oldGamePadStates[i].DPad.Down == ButtonState.Released) ||
                    (currentPad.DPad.Up == ButtonState.Pressed && _oldGamePadStates[i].DPad.Up == ButtonState.Released))
                {
                    _isSelected = !_isSelected;
                    HighlightButton();
                }

                // Confirm (A on Xbox, X on PS4)
                if (currentPad.Buttons.A == ButtonState.Pressed && _oldGamePadStates[i].Buttons.A == ButtonState.Released)
                {
                    if (_isSelected)
                    {
                        StartButton.DoClick();
                    }
                }

                // Save state for next frame
                _oldGamePadStates[i] = currentPad;
            }

            // Handle Enter on keyboard
            if (currentKeyboard.IsKeyDown(Keys.Enter) && _oldKeyboardState.IsKeyUp(Keys.Enter))
            {
                if (_isSelected)
                {
                    StartButton.DoClick();
                }
            }

            _oldKeyboardState = currentKeyboard;
        }

        private void HighlightButton()
        {
            if (_isSelected)
            {
                Color highlightColor = Color.Yellow;

                StartButton.Background = new SolidBrush(new Color(60, 60, 60)); 
                StartButton.Border = new SolidBrush(highlightColor);            
                ((Label)StartButton.Content).TextColor = highlightColor;        
            }
            else
            {
                Color normalColor = Color.White;

                StartButton.Background = new SolidBrush(new Color(30, 30, 30)); 
                StartButton.Border = new SolidBrush(normalColor);               
                ((Label)StartButton.Content).TextColor = normalColor;           
            }
        }
    }
}

