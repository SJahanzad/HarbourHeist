using Myra;
using Myra.Graphics2D.UI;
using System.IO;
using FontStashSharp;
using Myra.Graphics2D;

namespace GameLab
{
    public class UI
    {
        public static readonly int BUTTON_HEIGHT = 100;
        public static readonly int FONT_SIZE = 50;
        public static readonly Thickness BORDER_THICKNESS = new Thickness(1);

        private GameLabGame Game { get; set; }
        public Desktop Desktop  { get; private set; }
        public FontSystem FontSystem  { get; private set; }
        private MainMenu MainMenu { get; set; }
        private Lobby Lobby { get; set; }
        private GameOver GameOver { get; set; }
        private Tutorial Tutorial { get; set; }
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
            Lobby = new Lobby(Game, this);
            Tutorial = new Tutorial(Game, this);

            MainMenu.Initialize();
            Lobby.Initialize();
            Tutorial.Initialize();
            //Inventory.Initialize();
        }

        public void Draw()
        {
            if (Game.GameState == GameState.MainMenu)
                MainMenu.Draw();
            //else if (Game.GameState == GameState.InGame)
                //Inventory.Draw();
            else if (Game.GameState == GameState.Lobby)
                Lobby.Draw();
            else if (Game.GameState == GameState.Tutorial)
                Tutorial.Draw();
            else if (Game.GameState == GameState.GameOver && GameOver != null)
                GameOver.Draw();

            Desktop.Render();
        }

        public void Update()
        {
            if (Game.GameState == GameState.MainMenu)
                MainMenu.Update();
            else if (Game.GameState == GameState.InGame)
                Desktop.Root = null;
            else if (Game.GameState == GameState.Lobby)
                Lobby.Update();
            else if (Game.GameState == GameState.Tutorial)
                Tutorial.Update();
            else if (Game.GameState == GameState.GameOver)
            {
                if (GameOver == null)
                {
                    GameOver = new GameOver(Game, this, Game.WinnerIndex);
                    GameOver.Initialize();
                }
                GameOver.Update();
            }
                
        }

        /*public void ShowMainMenu()
        {
            Game.GameState = GameState.MainMenu;
            Desktop.Root = _mainMenu;
        }

        public void ShowOptions()
        {
            _mainMenu.Widgets.Add(_optionsMenu);
        }

        public void ShowInGame()
        {
            _game.GameState = GameState.InGame;
            _desktop.Root = _inventoryPanel;
        }

        public void ShowLobby()
        {
            _game.GameState = GameState.Lobby;
            _desktop.Root = _lobbyPanel;
        }

        public void UpdateLobby()
        {
            _initLobby();
        }*/
    }
}
