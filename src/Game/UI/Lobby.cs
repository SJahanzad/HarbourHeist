using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class Lobby
    {
        private readonly GameLabGame Game;
        private readonly UI          UI;
        public  Panel                Panel { get; private set; }

        private Button[] buttons;
        private int      _selectedIndex = -1;
        private Label    WarningLabel;

        private KeyboardState _oldKeyboardState;
        private GamePadState[] _oldGamePadStates = new GamePadState[4];

        public Lobby(GameLabGame game, UI ui)
        {
            Game = game;
            UI   = ui;
        }

        public void Initialize()
        {
            const int buttonHeight = 50;
            const int buttonWidth  = 330;
            
            int screenWidth = Game.GraphicsDevice.Viewport.Width;
            int totalButtonsWidth = buttonWidth * 5;
            int buttonGap = (screenWidth - totalButtonsWidth) / 4 + 20;
            buttonGap = MathHelper.Clamp(buttonGap, 20, 3000);

            var   border           = new Thickness(1);

            var menu = new HorizontalStackPanel
            {
                Height               = buttonHeight,
                HorizontalAlignment  = HorizontalAlignment.Center,
                VerticalAlignment    = VerticalAlignment.Top,
                Spacing              = buttonGap
            };

            buttons = new[]
            {
                MakeMapButton("Island Hop (Easy)",    330, buttonHeight, border),
                MakeMapButton("Four Villages (Medium)", 390, buttonHeight, border),
                MakeMapButton("Port Gamui (Hard)",    330, buttonHeight, border)
            };

            // instead of a simple foreach, do an indexed loop
            for (int i = 0; i < buttons.Length; i++)
            {
                int mapIndex = i;  // capture locally
                buttons[i].Click += (_,__) => {
                    Game.SelectMap(mapIndex);
                    Game.StartGame();
                };
                menu.Widgets.Add(buttons[i]);
            }


            WarningLabel = new Label
            {
                Text                = "Gather an even crew ‘fore we set sail!",
                Font                = UI.FontSystem.GetFont(40),
                HorizontalAlignment = HorizontalAlignment.Center,
                Visible             = false
            };

            var container = new VerticalStackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Top,
                Spacing             = 10
            };
            container.Widgets.Add(menu);
            container.Widgets.Add(WarningLabel);

            Panel = new Panel();
            Panel.Widgets.Add(container);
        }

        private Button MakeMapButton(string text, int w, int h, Thickness border)
        {
            return new Button
            {
                Content = new Label
                {
                    Text                = text,
                    Font                = UI.FontSystem.GetFont(40),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Center
                },
                Width           = w,
                Height          = h,
                Border          = new SolidBrush(Color.White),
                BorderThickness = border,
                Background      = new SolidBrush(new Color(30, 30, 30))
            };
        }

        public void Update()
        {
            if (UI.Desktop.Root != Panel)
                UI.Desktop.Root = Panel;

            int t0 = Game.Players.Count(p => p.IsActive && p.Team == Game.Team0);
            int t1 = Game.Players.Count(p => p.IsActive && p.Team == Game.Team1);
            bool canStart = (t0 > 0 && t0 == t1);

            foreach (var b in buttons)
            {
                b.Enabled = canStart;
                b.Opacity = canStart ? 1f : 0.5f;
            }
            WarningLabel.Visible = !canStart;

            if (!canStart && _selectedIndex != -1)
            {
                _selectedIndex = -1;
                HighlightButtons();
            }

            if (canStart)
            {
                foreach (var player in Game.Players)
                {
                    var local     = player;
                    Vector2 world = local.Position;

                    var mapArray  = Game.Map;
                    float ts      = Constants.TileSize;
                    float wWorld  = mapArray.GetLength(1) * ts;

                    Vector2 trigLeft   = new Vector2(wWorld * 0.25f, ts);
                    Vector2 trigCenter = new Vector2(wWorld * 0.50f, ts);
                    Vector2 trigRight  = new Vector2(wWorld * 0.75f, ts);

                    const float radius = 64f;
                    float dL = Vector2.Distance(world, trigLeft);
                    float dC = Vector2.Distance(world, trigCenter);
                    float dR = Vector2.Distance(world, trigRight);

                    int newSel = -1;
                    if (dL <= radius) newSel = 0;
                    else if (dC <= radius) newSel = 1;
                    else if (dR <= radius) newSel = 2;

                    if (newSel != _selectedIndex)
                    {
                        _selectedIndex = newSel;
                        HighlightButtons();
                    }

                    if (newSel != -1) break;
                }

                var kb = Keyboard.GetState();
                if (kb.IsKeyDown(Keys.Left) && _oldKeyboardState.IsKeyUp(Keys.Left))
                {
                    _selectedIndex = (_selectedIndex <= 0) ? buttons.Length - 1 : _selectedIndex - 1;
                    HighlightButtons();
                }
                else if (kb.IsKeyDown(Keys.Right) && _oldKeyboardState.IsKeyUp(Keys.Right))
                {
                    _selectedIndex = (_selectedIndex + 1) % buttons.Length;
                    HighlightButtons();
                }

                for (int i = 0; i < 4; i++)
                {
                    var pad = GamePad.GetState((PlayerIndex)i);

                    if (pad.DPad.Left == ButtonState.Pressed && _oldGamePadStates[i].DPad.Left == ButtonState.Released)
                    {
                        _selectedIndex = (_selectedIndex <= 0) ? buttons.Length - 1 : _selectedIndex - 1;
                        HighlightButtons();
                    }
                    else if (pad.DPad.Right == ButtonState.Pressed && _oldGamePadStates[i].DPad.Right == ButtonState.Released)
                    {
                        _selectedIndex = (_selectedIndex + 1) % buttons.Length;
                        HighlightButtons();
                    }

                    if (pad.Buttons.A == ButtonState.Pressed && _oldGamePadStates[i].Buttons.A == ButtonState.Released)
                    {
                        if (_selectedIndex >= 0) buttons[_selectedIndex].DoClick();
                    }

                    _oldGamePadStates[i] = pad;
                }

                if (kb.IsKeyDown(Keys.Enter) && _oldKeyboardState.IsKeyUp(Keys.Enter))
                {
                    if (_selectedIndex >= 0) buttons[_selectedIndex].DoClick();
                }

                _oldKeyboardState = kb;
            }
        }

        private void HighlightButtons()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                var b = buttons[i];
                if (i == _selectedIndex)
                {
                    b.Background = new SolidBrush(new Color(60, 60, 60));
                    b.Border     = new SolidBrush(Color.Yellow);
                    ((Label)b.Content).TextColor = Color.Yellow;
                }
                else
                {
                    b.Background = new SolidBrush(new Color(30, 30, 30));
                    b.Border     = new SolidBrush(Color.White);
                    ((Label)b.Content).TextColor = Color.White;
                }
            }
        }

        public void Draw()
        {
            // no manual drawing
        }
    }
}



