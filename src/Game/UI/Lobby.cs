using System;
using Microsoft.Xna.Framework;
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
        private VerticalStackPanel TeamInfoPanel { get; set; }
        private Button StartButton { get; set; }
        public Lobby(GameLabGame game, UI ui)
        {
            Game = game;
            UI = ui;
        }
        public void Initialize()
        {
            TeamInfoPanel = new();

            Label buttonText = new()
            {
                Text = "Start Game"
            };
            StartButton = new()
            {
                Content = buttonText,
                VerticalAlignment = VerticalAlignment.Bottom
            };
            StartButton.Click += (sender, args) =>
            {
                Game.lobbyDone = true;
                Game.GameState = GameState.InGame;
                Game.CurrentMapManager.ActivateMap();
            };

            Label teamRedLabel = new()
            {
                Text = "Team Red:"
            };
            Label teamBlueLabel = new()
            {
                Text = "Team Blue:"
            };
            TeamInfoPanel.Widgets.Add(teamRedLabel);
            foreach (Player player in Game.Players)
            {
                if (player.Team.TeamNumber == 0)
                {
                    Label playerLabel = new()
                    {
                        Text = "Player " + player._playerIndex
                    };
                    TeamInfoPanel.Widgets.Add(playerLabel);
                }
            }
            TeamInfoPanel.Widgets.Add(teamBlueLabel);
            foreach (Player player in Game.Players)
            {
                if (player.Team.TeamNumber == 1)
                {
                    Label playerLabel = new()
                    {
                        Text = "Player " + player._playerIndex
                    };
                    TeamInfoPanel.Widgets.Add(playerLabel);
                }
            }
            Panel = new()
            {
                Background = new SolidBrush(Color.Black),
                HorizontalAlignment = HorizontalAlignment.Center,
                Border = new SolidBrush(Color.Gray),
                Height = 200,
                Width = 100,
                BorderThickness = new Thickness(1)
            };
            Panel.Widgets.Add(TeamInfoPanel);
            Panel.Widgets.Add(StartButton);
        }

        public void Draw()
        {
            
        }

        public void Update()
        {
            if(UI.Desktop.Root != Panel)
            {
                UI.Desktop.Root = Panel;
            }

            TeamInfoPanel.Widgets.Clear();
            Label teamRedLabel = new()
            {
                Text = "Team Red:"
            };
            Label teamBlueLabel = new()
            {
                Text = "Team Blue:"
            };
            TeamInfoPanel.Widgets.Add(teamRedLabel);
            foreach (Player player in Game.Players)
            {
                if (player.Team.TeamNumber == 0)
                {
                    Label playerLabel = new()
                    {
                        Text = "Player " + player._playerIndex
                    };
                    TeamInfoPanel.Widgets.Add(playerLabel);
                }
            }
            TeamInfoPanel.Widgets.Add(teamBlueLabel);
            foreach (Player player in Game.Players)
            {
                if (player.Team.TeamNumber == 1)
                {
                    Label playerLabel = new()
                    {
                        Text = "Player " + player._playerIndex
                    };
                    TeamInfoPanel.Widgets.Add(playerLabel);
                }
            }
        }
    }
}