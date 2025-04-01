using System;
using FontStashSharp.RichText;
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
        private Button StartButton { get; set; }
        public Lobby(GameLabGame game, UI ui)
        {
            Game = game;
            UI = ui;
        }
        public void Initialize()
        {
            int buttonHeight = 50;
            int buttonWidth = 300;
            int buttonCount = 1;
            Thickness borderThickness = new Thickness(1);
            VerticalStackPanel menu = new()
            {
                Height = buttonHeight*buttonCount,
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
            StartButton = new()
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

            Panel = new();
            menu.Widgets.Add(StartButton);
            Panel.Widgets.Add(menu);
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
        }
    }
}