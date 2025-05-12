using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class Tutorial
    {
        private GameLabGame Game { get; set; }
        private UI UI { get; set; }
        private Panel Panel { get; set; }
        private Button BackButton { get; set; }

        // input state tracking
        private KeyboardState _oldKeyboardState;
        private GamePadState[] _oldGamePadStates = new GamePadState[4];
        private bool _isSelected = false;
        private bool _proximity = false;
        private bool _prevProximity = false;

        public Tutorial(GameLabGame game, UI ui)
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
                Text = "Go Back",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            BackButton = new Button
            {
                Content = buttonText,
                Height = buttonHeight,
                Width = buttonWidth,
                Border = new SolidBrush(Color.White),
                BorderThickness = borderThickness,
                VerticalAlignment = VerticalAlignment.Stretch,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            BackButton.Click += (sender, args) =>
            {
                Game.CurrentMapManager.SetToMockOrderList();
                Game.GoToPreviousGameState();
            };

            menu.Widgets.Add(BackButton);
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

            _proximity = Utils.IsMiddleUIButtonSelected(Game);
            if (_proximity != _prevProximity) {
                if (_proximity)
                {
                    if (!_isSelected)
                    {
                        _isSelected = true;
                        HighlightButton();
                    }
                }
                else
                {
                    if (_isSelected)
                    {
                        _isSelected = false;
                        HighlightButton();
                    }
                }
                _prevProximity = _proximity;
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
                        BackButton.DoClick();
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
                    BackButton.DoClick();
                }
            }

            _oldKeyboardState = currentKeyboard;
        }

        private void HighlightButton()
        {
            if (_isSelected)
            {
                Color highlightColor = Color.Yellow;

                BackButton.Background = new SolidBrush(new Color(60, 60, 60)); 
                BackButton.Border = new SolidBrush(highlightColor);            
                ((Label)BackButton.Content).TextColor = highlightColor;        
            }
            else
            {
                Color normalColor = Color.White;

                BackButton.Background = new SolidBrush(new Color(30, 30, 30)); 
                BackButton.Border = new SolidBrush(normalColor);               
                ((Label)BackButton.Content).TextColor = normalColor;           
            }
        }
    }
}

