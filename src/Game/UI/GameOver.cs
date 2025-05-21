using Microsoft.Xna.Framework;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.TextureAtlases;
using System;

namespace GameLab
{
    public class GameOver
    {
        private GameLabGame _game;
        private UI _ui;
        private Panel _panel;
        public int TeamIndex { get; set; }
        private MenuButtonGroup _buttons;

        public GameOver(GameLabGame game, UI ui, int teamIndex)
        {
            _game = game;
            _ui = ui;
            TeamIndex = teamIndex;
        }

        public void Initialize()
        {
            Label gameOverLabel = new()
            {
                Text = "Game Over",
                Font = _ui.FontSystem.GetFont(150),
                Padding = new Thickness(0, 30, 0, 20),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextColor = TeamIndex == 0 ? Color.Black : Color.White
            };
            string teamWonText = "Team " + (TeamIndex == 0 ? "Dark" : "Light") + " has looted and left!";
            Label teamWonLabel = new()
            {
                Text = teamWonText,
                Font = _ui.FontSystem.GetFont(50),
                Padding = new Thickness(UI.BUTTON_WIDTH / 2, 0, UI.BUTTON_WIDTH / 2, 60),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextColor = TeamIndex == 0 ? Color.Black : Color.White
            };


            VerticalStackPanel scrollPanel = new()
            {
                Width = teamWonLabel.Width,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Border = new SolidBrush(Color.Transparent),
                BorderThickness = UI.BORDER_THICKNESS,
                Margin = new Thickness(0, 0, 0, 100),
            };

            scrollPanel.Background = new TextureRegion(Art.MainMenuScroll);


            VerticalStackPanel centered = new()
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };

            var buttons = new MenuButton[2];
            buttons[0] = new(
                "New game",
                _ui,
                (sender, args) => { _game.EnterLobby(); }
            );
            buttons[1] = new(
                "Quit",
                _ui,
                (sender, args) => { _game.Exit(); }
            );
            _buttons = new(_ui, buttons);

            scrollPanel.Widgets.Add(gameOverLabel);
            scrollPanel.Widgets.Add(teamWonLabel);

            centered.Widgets.Add(scrollPanel);
            centered.Widgets.Add(_buttons.Widget);

            _panel = new()
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            _panel.Widgets.Add(centered);
        }

        public void Draw()
        {

        }

        public void Update(GameTime gameTime)
        {
            if (_ui.Desktop.Root != _panel)
            {
                _ui.Desktop.Root = _panel;
            }
            _buttons.Update(gameTime);
        }
    }
}
