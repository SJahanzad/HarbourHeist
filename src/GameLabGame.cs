using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using nkast.Aether.Physics2D.Dynamics;
using AetherPhysics = nkast.Aether.Physics2D.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;


namespace GameLab
{
    public class GameLabGame : Game
    {

        //RL Server:
        private RLServer _rlServer { get; set; }

        // Graphics
        private GraphicsDeviceManager _graphics { get; set; }
        public SpriteBatchWrapper? SpriteBatchWrapper { 
            get
            {
                if (CurrentMapManager == null)
                {
                    return null;
                }
                return CurrentMapManager.SpriteBatch;
            }
        }

        // Maps
        private MapManager LobbyMapManager { get; set; }
        private MapManager MainMapManager { get; set; }
        private MapManager TutorialMapManager { get; set; }
        public MapManager? CurrentMapManager
        {
            get
            {
                if (GameState == GameState.Lobby)
                {
                    return LobbyMapManager;
                }
                else if (GameState == GameState.Tutorial)
                {
                    return TutorialMapManager;
                }
                else if (GameState == GameState.InGame || GameState == GameState.GameOver)
                {
                    return MainMapManager;
                }
                else
                {
                    return null;
                }
            }
        }
        public Building[,] Map { 
            get
            {
                if (CurrentMapManager == null)
                {
                    return new Building[0, 0];
                }
                return CurrentMapManager.Map;
            }
        }

        // Teams and players
        public Team Team0 { get; set; }
        public Team Team1 { get; set; }
        public Player[] Players { get; private set; }
        public int WinnerIndex { get; set; }

        // UI
        public UI UI { get; set; }
        PlayerInfo PlayerInfo { get; set; }
        IPlayerInputWrapper _inputs;

        // State management
        public GameState GameState { get; private set; }
        public GameState NextGameState { get; private set; }
        private GameState _previousGameState;

        private Dictionary<Item, int> SharedOrderList;

        // Entities
        public NPC[] NPCs { get; private set; }

        // Physics
        public World World { get; private set; }

        public GameLabGame()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            UI = new UI(this);
            PlayerInfo = new PlayerInfo(this);
        }

        protected override void Initialize()
        {
            // Initialize the physics world
            World = new World();
            World.Gravity = AetherPhysics.Vector2.Zero;

            Console.WriteLine("Game.Initialize");
            
            // Load configuration files
            ConfigurationManager.Initialize();
            WorkshopConfigManager.Initialize();

            SharedOrderList = Utils.GenerateRandomOrderList();
            ConfigurationManager.GetConfig().OrderList = SharedOrderList.ToDictionary(
                kvp => kvp.Key.ToString(),
                kvp => kvp.Value
            );

            // Set screen size
            _graphics.PreferredBackBufferWidth = 1920;
            _graphics.PreferredBackBufferHeight = 1080;
            _graphics.HardwareModeSwitch = false;
            _graphics.IsFullScreen = true;
            _graphics.ApplyChanges();
            _graphics.HardwareModeSwitch = true;
            _graphics.ApplyChanges();

            // State management
            _previousGameState = GameState.NotStarted;
            GameState = GameState.NotStarted;
            NextGameState = GameState.MainMenu;

            _rlServer = new RLServer(ConfigurationManager.GetConfig().RLServer.Port);

            AllPlayerInput.Initialize();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            Console.WriteLine("Game.LoadContent");
            
            // Load all art
            Art.LoadContent(this, Content);

            // Create teams (needs to be above map loading, since Map depends on Teams)
            Team0 = new Team(0);
            Team1 = new Team(1);
            Players = new Player[4];
            // please do not change these following 4 lines, otherwise powerups start breaking:
            Players[0] = new Player(PlayerIndex.One, Team0, this, _graphics.GraphicsDevice);
            Players[1] = new Player(PlayerIndex.Two, Team0, this, _graphics.GraphicsDevice);
            Players[2] = new Player(PlayerIndex.Three, Team1, this, _graphics.GraphicsDevice);
            Players[3] = new Player(PlayerIndex.Four, Team1, this, _graphics.GraphicsDevice);

            // Create and load maps
            MainMapManager = new MapManager(this, "map");
            LobbyMapManager = new MapManager(this, "lobby");
            TutorialMapManager = new MapManager(this, "tutorial");
            MainMapManager.LoadContent(Content, GraphicsDevice, Window);
            LobbyMapManager.LoadContent(Content, GraphicsDevice, Window);
            TutorialMapManager.LoadContent(Content, GraphicsDevice, Window);

            // Create NPCs
            NPCs = new NPC[ConfigurationManager.GetConfig().NPC.NumNPCs];

            // Sound
            SoundManager.LoadContent(Content);

            // UI
            UI.Initialize();
        }

        protected void HandleBots() {
            // handle bots
            string input = "";
            if (_rlServer.Connected)
            {
                input = _rlServer.Receive();
                if (input != null)
                {
                    var response = new RLResponse
                    {
                        state = new float[] { 1f, 2f, 3f, 4f, 5f },
                        reward = 0.5f,
                        done = false
                    };

                    string json = JsonConvert.SerializeObject(response);
                    _rlServer.Send(json);
                }
            }
            Dictionary<string, BotResponse> botActions = 
                JsonConvert.DeserializeObject<Dictionary<string, BotResponse>>(input);
            BotResponse botResponse1 = botActions["action1"];
            BotResponse botResponse2 = botActions["action2"];
            AllPlayerInput.AcceptBotResponses(botResponse1, botResponse2);
            Players[2].AcceptBotResponse(botResponse1);
            Players[3].AcceptBotResponse(botResponse2);
            Console.WriteLine(botResponse1.ToString());
            Console.WriteLine("");
        }
        protected override void Update(GameTime gameTime)
        {
            this.HandleBots();
            // Static stuff
            AllPlayerInput.Update(gameTime);
            ConfigurationManager.Update(gameTime);
            WorkshopConfigManager.Update(gameTime);

            this.UpdateGameState(gameTime);
            
            // Update the UI
            UI.Update(gameTime);

            // Update music
            UpdateMusic(gameTime);

            // In game stuff
            if (
                GameState == GameState.InGame ||
                GameState == GameState.Tutorial ||
                GameState == GameState.Lobby
            )
            {
                CurrentMapManager.Update(gameTime);

                UpdatePlayers(gameTime);
                UpdateNPCs(gameTime);

                World.Step((float)gameTime.ElapsedGameTime.TotalSeconds);
                UpdateWin();
            }
        }

        protected void UpdateGameState(GameTime gameTime)
        {
            if (AllPlayerInput.MenuBackPressed())
            {
                if (GameState == GameState.Paused)
                {
                    NextGameState = _previousGameState;
                }
                else
                {
                    NextGameState = GameState.Paused;
                }
            }

            if (NextGameState != GameState)
            {
                bool activateMap = true;
                bool clearPlayerInventory = true;
                bool clearPlayerPowerUps = true;

                // Exiting paused screen
                if (GameState == GameState.Paused)
                {
                    // Clear map when we are not simply resuming
                    activateMap = NextGameState != _previousGameState;
                    clearPlayerInventory = NextGameState != _previousGameState;
                    clearPlayerPowerUps = NextGameState != _previousGameState;
                }

                // Set new state
                System.Console.WriteLine($"Game state changed from {GameState} to {NextGameState}");
                _previousGameState = GameState;
                GameState = NextGameState;

                // Apply new game state
                if (CurrentMapManager != null)
                {
                    if (activateMap)
                    {
                        CurrentMapManager.ActivateMap(gameTime);
                    }
                    if (clearPlayerInventory)
                    {
                        ClearPlayerInventory();
                    }
                    if (clearPlayerPowerUps)
                    {
                        ClearPlayerPowerUps();
                    }
                }
            }
        }

        private void UpdatePlayers(GameTime gameTime)
        {
            foreach (Player player in Players)
            {
                player.Update(gameTime);
            }
        }

        private void UpdateNPCs(GameTime gameTime)
        {
            for (int i = 0; i < NPCs.Length; i++)
            {
                NPCs[i].Update(gameTime);
            }
        }

        private void UpdateMusic(GameTime gameTime)
        {
            bool shouldPlayMenuMusic = (
                GameState == GameState.MainMenu ||
                GameState == GameState.Lobby ||
                GameState == GameState.Tutorial
            );

            bool shouldPlayGameMusic = (
                GameState == GameState.InGame ||
                GameState == GameState.GameOver
            );

            if (shouldPlayGameMusic && !SoundManager.GameMusicPlaying)
            {
                SoundManager.StopMusic();
                SoundManager.PlayMusic("menu_theme");
                SoundManager.GameMusicPlaying = true;
            }
            
            if (shouldPlayMenuMusic && !SoundManager.MenuMusicPlaying)
            {
                SoundManager.StopMusic();
                SoundManager.PlayMusic("inGame_theme");
                SoundManager.MenuMusicPlaying = true;
            }
        }

        private void UpdateWin() {
            if (CurrentMapManager == null) return;
            var ship0 = CurrentMapManager.Ship0;
            var ship1 = CurrentMapManager.Ship1;
            if((GameState != GameState.InGame && GameState != GameState.Tutorial) || ship0 == null || ship1 == null) return;
            
            if (ship0.IsReady)
            {
                if (GameState == GameState.Tutorial) {
                    this.EnterLobby();
                } else {
                    NextGameState = GameState.GameOver;
                    WinnerIndex = 0;
                }
            }
            else if(ship1.IsReady)
            {
                if (GameState == GameState.Tutorial) {
                    this.EnterLobby();
                } else {
                    NextGameState = GameState.GameOver;
                    WinnerIndex = 1;
                }
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            
            if(CurrentMapManager == null)
            {
                UI.Draw();
                return;
            }
            
            CurrentMapManager.Draw(gameTime);
            var spriteBatch = CurrentMapManager.SpriteBatch;
            spriteBatch.Begin();
            DrawNPCs(spriteBatch, gameTime);
            DrawPlayers(spriteBatch, gameTime);
            PlayerInfo.Draw(spriteBatch, gameTime);
            UI.Draw();
            spriteBatch.End();
        }

        private void DrawPlayers(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            foreach (Player player in Players)
            {
                player.Draw(spriteBatch, gameTime);
            }
        }

        private void DrawNPCs(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            for (int i = 0; i < NPCs.Length; i++)
            {
                NPCs[i].Draw(spriteBatch);
            }
        }

        // To ensure players don't take items from the lobby to the game:
        private void ClearPlayerInventory() {
            foreach (Player player in Players){
                player.ClearInventory();
            }
        }

        private void ClearPlayerPowerUps() {
            foreach (Player player in Players){
                player.ClearPowerUp();
            }
        }

        /*
         * Call this function when going from Lobby to InGame.
         */
        public void StartGame()
        {
            if (GameState != GameState.Lobby)
            {
                throw new InvalidOperationException("Game can only be started from Lobby state.");
            }

            NextGameState = GameState.InGame;
        }

        /*
         * Go to lobby.
         */
        public void EnterLobby()
        {
            if (
                !(GameState != GameState.Paused && _previousGameState != GameState.Tutorial) &&
                !(GameState != GameState.MainMenu || GameState != GameState.GameOver)
            )
            {
                throw new InvalidOperationException("Invalid state transition to Lobby.");
            }

            NextGameState = GameState.Lobby;
        }

        /*
         * Go to tutorial.
         */
        public void EnterTutorial()
        {
            if (GameState != GameState.MainMenu && GameState != GameState.Lobby)
            {
                throw new InvalidOperationException("Game can only be started from MainMenu state.");
            }

            NextGameState = GameState.Tutorial;
        }

        /*
         * Pause game.
         */
        public void PauseGame()
        {
            if (GameState != GameState.InGame && GameState != GameState.Tutorial && GameState != GameState.Lobby)
            {
                throw new InvalidOperationException("Invalid state transition to Paused.");
            }

            NextGameState = GameState.Paused;
        }

        /*
         * Resume game.
         */
        public void ResumeGame()
        {
            if (GameState != GameState.Paused)
            {
                throw new InvalidOperationException("Game can only be resumed from Paused state.");
            }

            NextGameState = _previousGameState;
        }

        /*
         * Abandon game.
         */
        public void GoToMainMenu()
        {
            if (GameState != GameState.Paused && GameState != GameState.GameOver)
            {
                throw new InvalidOperationException("Invalid state transition to MainMenu.");
            }

            NextGameState = GameState.MainMenu;
        }
    }
}
