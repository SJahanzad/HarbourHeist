using System;
using Microsoft.Xna.Framework;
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
            //RichTextDefaults.FontResolver = fontName => _fontSystem.GetFont(25);
            VerticalMenu menu = new()
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            MenuItem start = new()
            {
                Text = "Start Game",
            };

            start.Selected += (sender, args) =>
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

            MenuItem options = new()
            {
                Text = "Options",
            };

            options.Selected += (sender, args) =>
            {
                Panel.Widgets.Add(OptionsMenu.Window);
            };

            MenuItem exit = new()
            {
                Text = "Quit",
            };

            exit.Selected += (sender, args) =>
            {
                Game.Exit();
            };

            menu.Items.Add(start);
            menu.Items.Add(options);
            menu.Items.Add(exit);

            Panel = new();
            Panel.Widgets.Add(menu);

            OptionsMenu = new OptionsMenu();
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