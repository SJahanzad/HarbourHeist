using Myra;
using Myra.Graphics2D.UI;
using System.IO;
using FontStashSharp;
using Myra.Graphics2D;
using Microsoft.Xna.Framework;
using System;

namespace GameLab
{
    public class UI
    {
        public static readonly int BUTTON_HEIGHT = 100;
        public static readonly int FONT_SIZE = 50;
        public static readonly int BUTTON_WIDTH = 300;
        public static readonly Thickness BORDER_THICKNESS = new Thickness(1);

        private GameLabGame Game { get; set; }
        public Desktop Desktop  { get; private set; }
        public FontSystem FontSystem  { get; private set; }
        private MainMenu MainMenu { get; set; }
        private GamePauseMenu GamePauseMenu { get; set; }
        private LobbyPauseMenu LobbyPauseMenu { get; set; }
        private bool _lobbyPause { get; set; } = false;

        private Lobby Lobby { get; set; }
        private GameOver GameOver { get; set; }
        private Tutorial Tutorial { get; set; }
        private TutorialLobby TutorialLobby { get; set; }
        private TutorialWorkshop TutorialWorkshop { get; set; }
        private TutorialPowerup TutorialPowerup { get; set; }
        public UI(GameLabGame game)
        {
            Game = game;
        }

        public void Initialize()
        {
            MyraEnvironment.Game = Game;
            Desktop = new Desktop();
            byte[] ttfData = File.ReadAllBytes("Content/Font/Font.otf");
            FontSystem = new FontSystem();
            FontSystem.AddFont(ttfData);

            MainMenu = new MainMenu(Game, this);
            GamePauseMenu = new GamePauseMenu(Game, this);
            LobbyPauseMenu = new LobbyPauseMenu(Game, this);
            Lobby = new Lobby(Game, this);
            Tutorial = new Tutorial(Game, this);
            TutorialLobby = new TutorialLobby(Game, this);
            TutorialWorkshop = new TutorialWorkshop(Game, this);
            TutorialPowerup = new TutorialPowerup(Game, this);
            MainMenu.Initialize();
            GamePauseMenu.Initialize();
            LobbyPauseMenu.Initialize();
            Lobby.Initialize();
            Tutorial.Initialize();
            TutorialLobby.Initialize();
            TutorialWorkshop.Initialize();
            TutorialPowerup.Initialize();
        }

        public void Draw(GameTime gameTime)
        {
            if (Game.GameState == GameState.MainMenu)
            {
                float now = (float)gameTime.TotalGameTime.TotalSeconds;
                Rectangle splashScreenRect;
                if (now - Game.mainMenuStartTime < Game.SplashScreenDuration)
                {
                    splashScreenRect = new Rectangle(0, 0, Game.CurrentMapManager.PixelWidth, Game.CurrentMapManager.PixelHeight);
                }
                else
                {
                    int height = (int)(BUTTON_HEIGHT * 1.5f);
                    int width = height * 3 / 2;
                    // TODO: Figure out arbitrary offset
                    int x = (Game.CurrentMapManager.PixelWidth - width) / 2 + 15;
                    int y = (int)((Game.CurrentMapManager.PixelHeight - height - BUTTON_HEIGHT * 3.5) / 2);
                    splashScreenRect = new Rectangle(x, y, width, height);
                }

                Game.SpriteBatchWrapper.Begin();
                Game.SpriteBatchWrapper.Draw(Art.Splash, splashScreenRect, Color.White);
                Game.SpriteBatchWrapper.End();
            }
            else if (Game.GameState == GameState.Paused && Game.PreviousGameState == GameState.InGame)
            {
                GamePauseMenu.Draw();
                _lobbyPause = false;
            }
            else if (Game.GameState == GameState.Paused && Game.PreviousGameState == GameState.Lobby)
            {
                LobbyPauseMenu.Draw();
                _lobbyPause = true;
            }
            else if (Game.GameState == GameState.Lobby)
                Lobby.Draw();
            else if (Game.GameState == GameState.Tutorial)
                Tutorial.Draw();
            else if (Game.GameState == GameState.TutorialLobby)
                TutorialLobby.Draw();
            else if (Game.GameState == GameState.TutorialWorkshop)
                TutorialWorkshop.Draw();
            else if (Game.GameState == GameState.TutorialPowerup)
                TutorialPowerup.Draw();
            else if (Game.GameState == GameState.GameOver && GameOver != null)
                GameOver.Draw();

            Desktop.Render();
        }

        public void Update(GameTime gameTime)
        {
            float now = (float)gameTime.TotalGameTime.TotalSeconds;
            if (Game.GameState == GameState.MainMenu && now - Game.mainMenuStartTime > Game.SplashScreenDuration)
                MainMenu.Update(gameTime);
            else if (Game.GameState == GameState.Paused && !_lobbyPause)
                GamePauseMenu.Update(gameTime);
            else if (Game.GameState == GameState.Paused && _lobbyPause)
                LobbyPauseMenu.Update(gameTime);
            else if (Game.GameState == GameState.InGame)
            {
                Desktop.Root = null;
                GameOver = null;
            }
            else if (Game.GameState == GameState.Lobby)
                Lobby.Update();
            else if (Game.GameState == GameState.Tutorial)
                Tutorial.Update();
            else if (Game.GameState == GameState.TutorialLobby)
                TutorialLobby.Update();
            else if (Game.GameState == GameState.TutorialWorkshop)
                TutorialWorkshop.Update();
            else if (Game.GameState == GameState.TutorialPowerup)
                TutorialPowerup.Update();
            else if (Game.GameState == GameState.GameOver)
            {
                if (GameOver == null)
                {
                    GameOver = new GameOver(Game, this, Game.WinnerIndex);
                    GameOver.Initialize();
                }
                GameOver.Update(gameTime);
            }
                
        }
    }
}
