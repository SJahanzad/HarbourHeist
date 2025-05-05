using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;
using System.Linq;


namespace GameLab
{
    public class Lobby
    {
        private GameLabGame Game { get; set; }
        private UI UI { get; set; }
        private Panel Panel { get; set; }
        private Button StartButton { get; set; }
        private Label WarningLabel;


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
                Spacing = 10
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
                Game.StartGame();
            };

            menu.Widgets.Add(StartButton);

            WarningLabel = new Label
            {
                Text = "Gather an even crew (2 vs 2) ‘fore we set sail!",
                Font = UI.FontSystem.GetFont(30),                  
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin              = new Thickness(-110, 0, 0, 0),
                Visible = false
            };
            menu.Widgets.Add(WarningLabel);

            Panel = new Panel();
            Panel.Widgets.Add(menu);
        }

        public void Draw()
        {
            // nothing to draw manually
        }

        public void Update()
        {
            // ensure our lobby panel is displayed
            if (UI.Desktop.Root != Panel)
            {
                UI.Desktop.Root = Panel;
            }

            // Check team sizes
            int t0 = Game.Players.Count(p => p.Team == Game.Team0);
            int t1 = Game.Players.Count(p => p.Team == Game.Team1);
            bool canStart = (t0 == 2 && t1 == 2);

            // enable/disable the button & set opacity
            StartButton.Enabled = canStart;
            StartButton.Opacity = canStart ? 1f : 0.5f;

            // show warning label when you cannot start
            WarningLabel.Visible = !canStart;

            // If we can’t start, clear any current selection highlight
            if (!canStart && _isSelected)
            {
                _isSelected = false;
                HighlightButton();
            }

            // 3) Only process navigation & “click” if start is allowed
            if (canStart)
            {
                var currentKeyboard = Keyboard.GetState();

                // keyboard UP/DOWN toggles highlight
                if ((currentKeyboard.IsKeyDown(Keys.Down) && _oldKeyboardState.IsKeyUp(Keys.Down)) ||
                    (currentKeyboard.IsKeyDown(Keys.Up)   && _oldKeyboardState.IsKeyUp(Keys.Up)))
                {
                    _isSelected = !_isSelected;
                    HighlightButton();
                }

                // controller navigation & confirm
                for (int i = 0; i < 4; i++)
                {
                    var currentPad = GamePad.GetState((PlayerIndex)i);

                    // D‐pad up/down
                    if ((currentPad.DPad.Down == ButtonState.Pressed && _oldGamePadStates[i].DPad.Down == ButtonState.Released) ||
                        (currentPad.DPad.Up   == ButtonState.Pressed && _oldGamePadStates[i].DPad.Up   == ButtonState.Released))
                    {
                        _isSelected = !_isSelected;
                        HighlightButton();
                    }

                    // “A” button to click
                    if (currentPad.Buttons.A == ButtonState.Pressed && _oldGamePadStates[i].Buttons.A == ButtonState.Released)
                    {
                        if (_isSelected)
                        {
                            StartButton.DoClick();
                        }
                    }

                    _oldGamePadStates[i] = currentPad;
                }

                // Enter key to click
                if (currentKeyboard.IsKeyDown(Keys.Enter) && _oldKeyboardState.IsKeyUp(Keys.Enter))
                {
                    if (_isSelected)
                    {
                        StartButton.DoClick();
                    }
                }

                _oldKeyboardState = currentKeyboard;
            }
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

