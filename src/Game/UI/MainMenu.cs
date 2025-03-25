using System;
using FontStashSharp.RichText;
using Microsoft.Xna.Framework;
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

        public MainMenu(GameLabGame game, UI ui){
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
                Height = buttonHeight*buttonCount,
                Width = buttonHeight*buttonCount,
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

            Panel = new();
            Panel.Widgets.Add(menu);

            OptionsMenu = new OptionsMenu(UI);
            OptionsMenu.Initialize();
        }
        public void Draw()
        {
            
        }

        public void Update()
        {
            if(UI.Desktop.Root != Panel)
            {
                UI.Desktop.Root = Panel;
                UI.Desktop.Render();
            }
        }
    }
}