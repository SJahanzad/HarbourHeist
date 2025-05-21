using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using nkast.Aether.Physics2D.Dynamics;
using AetherPhysics = nkast.Aether.Physics2D.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Microsoft.Xna.Framework.Input;


namespace GameLab
{
    public class GameLabGame : Game
    {

        //RL Server:
        private RLServer _rlServer { get; set; }
        private bool _rlMode; //skip everything not required for bot training
        public float mainMenuStartTime { get; private set; } = 0f;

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
        private MapManager SecondMapManager { get; set; }
        private MapManager ThirdMapManager { get; set; }
        private MapManager TutorialMapManager { get; set; }
        private MapManager TutorialLobbyMapManager { get; set; }
        private MapManager TutorialWorkshopMapManager { get; set; }
        private MapManager TutorialPowerupMapManager { get; set; }
        private MapManager _selectedMapManager;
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
                else if (GameState == GameState.TutorialLobby)
                {
                    return TutorialLobbyMapManager;
                }
                else if (GameState == GameState.TutorialWorkshop)
                {
                    return TutorialWorkshopMapManager;
                }
                else if (GameState == GameState.TutorialPowerup)
                {
                    return TutorialPowerupMapManager;
                }
                else if (GameState == GameState.InGame || GameState == GameState.GameOver || GameState == GameState.MainMenu || GameState == GameState.Paused)
                {
                    return _selectedMapManager;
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
        public GameState PreviousGameState;
        
        private Dictionary<Item, int> SharedOrderList;
        public IReadOnlyDictionary<Item,int> CurrentOrderList => SharedOrderList;

        // Entities
        public NPC[] NPCs { get; private set; }

        // Physics
        public World World { get; private set; }

        public Effect CRTEffect;

        public float SplashScreenDuration { get; private set; }

        public GameLabGame()
        {
            _graphics = new GraphicsDeviceManager(this) {
                PreferredDepthStencilFormat = DepthFormat.Depth24Stencil8
            };
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            UI = new UI(this);
            PlayerInfo = new PlayerInfo(this);
        }

        protected override void Initialize()
        {
            _rlMode = false;
            
            // Initialize the physics world
            World = new World();
            World.Gravity = AetherPhysics.Vector2.Zero;

            Console.WriteLine("Game.Initialize");

            // Load configuration files
            ConfigurationManager.Initialize();
            WorkshopConfigManager.Initialize();
            LayerManager.Initialize(this);

            // SharedOrderList = Utils.GenerateRandomOrderList();
            // ConfigurationManager.GetConfig().OrderList = SharedOrderList.ToDictionary(
            //     kvp => kvp.Key.ToString(),
            //     kvp => kvp.Value
            // );

            // Set screen size
            if(true) {
                _graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
                _graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
                _graphics.IsFullScreen = true;
            } else {
                _graphics.PreferredBackBufferWidth = 1280;
                _graphics.PreferredBackBufferHeight = 1080;
                _graphics.IsFullScreen = false;
            }
            _graphics.HardwareModeSwitch = false;
            _graphics.ApplyChanges();
            _graphics.HardwareModeSwitch = true;
            _graphics.ApplyChanges();

            if(_rlMode) {
                // speedup game
                IsFixedTimeStep = true;
                TargetElapsedTime = TimeSpan.FromMilliseconds(64); // ~15 FPS
            }

            // State management
            PreviousGameState = GameState.NotStarted;
            GameState = GameState.NotStarted;
            if (_rlMode)
            {
                NextGameState = GameState.InGame;
            }
            else
            {
                NextGameState = GameState.MainMenu;
            }

            AllPlayerInput.Initialize(_rlMode);
            base.Initialize();
        }

        protected override void LoadContent()
        {
            Console.WriteLine("Game.LoadContent");
            var config = ConfigurationManager.GetConfig();
            
            // Load all art
            Art.LoadContent(this, Content);

            // Create teams (needs to be above map loading, since Map depends on Teams)
            Team0 = new Team(0);
            Team1 = new Team(1);
            Players = new Player[4];
            // please do not change these following 4 lines, otherwise powerups start breaking:
            Players[0] = new Player(PlayerIndex.One, Team0, this, _graphics.GraphicsDevice, _rlMode);
            Players[1] = new Player(PlayerIndex.Two, Team1, this, _graphics.GraphicsDevice, _rlMode);
            Players[2] = new Player(PlayerIndex.Three, Team0, this, _graphics.GraphicsDevice, _rlMode);
            Players[3] = new Player(PlayerIndex.Four, Team1, this, _graphics.GraphicsDevice, _rlMode);

            // Set splash screen duration
            SplashScreenDuration = config.UI.SplashScreenDuration;

            if(_rlMode) {
                _rlServer = new RLServer(ConfigurationManager.GetConfig().RLServer.Port, new[] { Players[2], Players[3]});
            }

            // Create and load maps
            MainMapManager = new MapManager(this, "port-gamui", config.NPC.NumNPCs);
            SecondMapManager = new MapManager(this, "island-hop", config.NPC.NumNPCs);
            ThirdMapManager = new MapManager(this, "four-villages", config.NPC.NumNPCs);
            LobbyMapManager = new MapManager(this, "lobby");
            TutorialMapManager = new MapManager(this, "tutorial");
            TutorialLobbyMapManager = new MapManager(this, "tutorial-lobby");
            TutorialWorkshopMapManager = new MapManager(this, "tutorial-workshop");
            TutorialPowerupMapManager = new MapManager(this, "tutorial-powerup");
            MainMapManager.LoadContent(Content, GraphicsDevice, Window);
            SecondMapManager.LoadContent(Content, GraphicsDevice, Window);
            ThirdMapManager.LoadContent(Content, GraphicsDevice, Window);
            LobbyMapManager.LoadContent(Content, GraphicsDevice, Window);
            TutorialMapManager.LoadContent(Content, GraphicsDevice, Window);
            TutorialLobbyMapManager.LoadContent(Content, GraphicsDevice, Window);
            TutorialWorkshopMapManager.LoadContent(Content, GraphicsDevice, Window);
            TutorialPowerupMapManager.LoadContent(Content, GraphicsDevice, Window);
            // For TitleScreen, pre-select map
            SelectMap(0);

            // Create NPCs
            NPCs = new NPC[ConfigurationManager.GetConfig().NPC.NumNPCs];

            // Sound
            SoundManager.LoadContent(Content, _rlMode);


            CRTEffect = Content.Load<Effect>("Shader/CRT");

            // UI
            UI.Initialize();
        }

        public void SelectMap(int mapIndex)
        {
            switch (mapIndex)
            {
                case 0:
                    _selectedMapManager = SecondMapManager; // Island Hop
                    break;
                case 1:
                    _selectedMapManager = ThirdMapManager;  // Four Villages
                    break;
                case 2:
                    _selectedMapManager = MainMapManager;   // Port Gamui
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(mapIndex));
            }
        }

        protected override void Update(GameTime gameTime)
        {
            if(_rlMode) { // has to be the last thing to observe
                _rlServer.UpdateBotMovement(GameState);
            }
            float t = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Static stuff
            AllPlayerInput.Update(gameTime);
            ConfigurationManager.Update(gameTime);
            WorkshopConfigManager.Update(gameTime);
            
            // CRT effect
            CRTEffect.Parameters["Time"].SetValue(t);
            CRTEffect.Parameters["ScreenSize"].SetValue(
            new Vector2(
                GraphicsDevice.PresentationParameters.BackBufferWidth, 
                GraphicsDevice.PresentationParameters.BackBufferHeight
                )
            );

            this.UpdateGameState(gameTime);
            
            // Update the UI
            UI.Update(gameTime);

            // Update music
            UpdateMusic(gameTime, GameState);
            // In game stuff
            if (
                GameState == GameState.InGame ||
                GameState.IsTutorial() ||
                GameState == GameState.Lobby
            )
            {
                CurrentMapManager.Update(gameTime);

                UpdatePlayers(gameTime);
                World.Step(t);
                UpdateWin(gameTime);
            }
            else if (GameState == GameState.MainMenu)
            {
                CurrentMapManager.UpdateTitleScreen(gameTime);
                World.Step(t);

                if (mainMenuStartTime == 0)
                {
                    mainMenuStartTime = (float)gameTime.TotalGameTime.TotalSeconds;
                }
            }
            if (_rlMode)
                { // has to be the last thing to observe
                    _rlServer.SendBotStates(GameState);
                }
            if(_rlMode && GameState == GameState.GameOver) {
                NextGameState = GameState.InGame;
            }
        }

        protected void UpdateGameState(GameTime gameTime)
        {
            if (AllPlayerInput.MenuBackPressed())
            {
                if (GameState == GameState.Paused)
                {
                    NextGameState = PreviousGameState;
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
                    activateMap = NextGameState != PreviousGameState;
                    clearPlayerInventory = NextGameState != PreviousGameState;
                    clearPlayerPowerUps = NextGameState != PreviousGameState;
                }

                // Set new state
                System.Console.WriteLine($"Game state changed from {GameState} to {NextGameState}");
                PreviousGameState = GameState;
                GameState = NextGameState;

                // Apply new game state
                if (CurrentMapManager != null)
                {
                    if (activateMap)
                    {
                        CurrentMapManager.ActivateMap(gameTime);

                        var config = ConfigurationManager.GetConfig();

                        if (config.AllowedOrderItems.TryGetValue(CurrentMapManager.MapName, out var allowedNames)&& allowedNames.Any())
                        {
                            var allowedItems = allowedNames
                            .Select(n => Enum.Parse<Item>(n))
                            .ToList();
                            SharedOrderList = Utils.GenerateRandomOrderList(allowedItems);
                        }
                        else
                        {
                            SharedOrderList = Utils.GenerateRandomOrderList();
                        }
                        // update JSON‐backed config so UI/serialization still uses it:
                        config.OrderList = SharedOrderList.ToDictionary(kvp => kvp.Key.ToString(),kvp => kvp.Value);

                        if (CurrentMapManager != null)
                        {
                            CurrentMapManager.SetOrderList(SharedOrderList);
                        }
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
            int activePlayers = 0;
            for (int i = 0; i < Players.Length; i++)
            {   
                if (i < 2) //
                {
                    Players[i].IsActive = true;
                    activePlayers++;
                }
                else
                {
                    var pad = GamePad.GetState((PlayerIndex)i);
                    Players[i].IsActive = pad.IsConnected;
                    if (Players[i].IsActive) {
                        activePlayers++;
                    }
                }
            }
            if (activePlayers == 3) {
                for (int i = 0; i < Players.Length; i++) {
                    Players[i].IsActive = true;
                }
            }
            foreach (var player in Players.Where(p => p.IsActive))
                    player.Update(gameTime);
        }


        private void UpdateNPCs(GameTime gameTime)
        {
            for (int i = 0; i < NPCs.Length; i++)
            {
                NPCs[i].Update(gameTime);
            }
        }

        private void UpdateMusic(GameTime gameTime, GameState gameState)
        {
            SoundManager.PlayMusic(gameState);
        }

        private void UpdateWin(GameTime gameTime) {
            if (CurrentMapManager == null) return;
            var ship0 = CurrentMapManager.Ship0;
            var ship1 = CurrentMapManager.Ship1;
            if((GameState != GameState.InGame && GameState != GameState.Tutorial) || ship0 == null || ship1 == null) return;

            if (ship0.IsReady)
            {
                WinGame(0);
            }
            else if(ship1.IsReady)
            {
                WinGame(1);
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            
            // if(_rlMode) { return; } // don't render for training

            GraphicsDevice.Clear(Color.Black);

            if (CurrentMapManager == null)
            {
                Console.WriteLine("CurrentMapManager is null");
                UI.Draw(gameTime);
                return;
            }
            else if (GameState == GameState.MainMenu || GameState == GameState.Paused)
            {
                var spriteBatch = CurrentMapManager.SpriteBatch;

                spriteBatch.BeginDrawing(GameState == GameState.GameOver);
                CurrentMapManager.DrawMap(gameTime);

                spriteBatch.Begin();

                CurrentMapManager.Draw(gameTime);
                DrawPlayers(spriteBatch, gameTime);
                //PlayerInfo.Draw(spriteBatch, gameTime);
                spriteBatch.End();
                spriteBatch.EndDrawing();
                spriteBatch.Begin();

                spriteBatch.End();
                //CurrentMapManager.IntroHighlightManager.Draw(gameTime);
                spriteBatch.Apply();
                base.Draw(gameTime);
                UI.Draw(gameTime);
            }
            else
            {

                var spriteBatch = CurrentMapManager.SpriteBatch;

                spriteBatch.BeginDrawing(GameState == GameState.GameOver);
                CurrentMapManager.DrawMap(gameTime);

                spriteBatch.Begin();

                CurrentMapManager.Draw(gameTime);
                DrawPlayers(spriteBatch, gameTime);
                PlayerInfo.Draw(spriteBatch, gameTime);

                spriteBatch.End();

                spriteBatch.EndDrawing();

                spriteBatch.Begin();
                UI.Draw(gameTime);
                spriteBatch.End();

                CurrentMapManager.IntroHighlightManager.Draw(gameTime);

                spriteBatch.Apply();

                base.Draw(gameTime);
            }
        }

        private void DrawPlayers(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            foreach (var player in Players.Where(p => p.IsActive))
                player.Draw(spriteBatch, gameTime);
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
            var config = ConfigurationManager.GetConfig();

            int activeCount = Players.Count(p => p.IsActive);
            if (activeCount == 2)
                config.PowerUp.Distribution[PowerUp.InventoryUnion] = 0;
            else
                config.PowerUp.Distribution[PowerUp.InventoryUnion] = 1;

            if (GameState != GameState.Lobby)
                throw new InvalidOperationException("Game can only be started from Lobby state.");

            NextGameState = GameState.InGame;
        }

        /*
         * Go to lobby.
         */
        public void EnterLobby()
        {
            if (
                !(GameState != GameState.Paused && PreviousGameState != GameState.TutorialLobby) &&
                !(GameState != GameState.MainMenu || GameState != GameState.GameOver)
            )
            {
                throw new InvalidOperationException("Invalid state transition to Lobby.");
            }
            _selectedMapManager = LobbyMapManager;
            NextGameState = GameState.Lobby;
        }

        /*
         * Go to tutorial.
         */
        public void EnterTutorial(BottleType bottleType)
        {
            if (GameState != GameState.MainMenu && GameState != GameState.Lobby && GameState != GameState.TutorialLobby && GameState != GameState.TutorialWorkshop && GameState != GameState.TutorialPowerup && GameState != GameState.Tutorial)
            {
                throw new InvalidOperationException("Invalid state transition to Tutorial.");
            }

            if (bottleType == BottleType.None) {
                NextGameState = GameState.TutorialLobby;
            } else if (bottleType == BottleType.Workshop) {
                NextGameState = GameState.TutorialWorkshop;
            } else if (bottleType == BottleType.Powerup) {
                NextGameState = GameState.TutorialPowerup;
            } else if (bottleType == BottleType.Full) {
                NextGameState = GameState.Tutorial;
            }
        }

        /*
         * Pause game.
         */
        public void PauseGame()
        {
            if (GameState != GameState.InGame && !GameState.IsTutorial() && GameState != GameState.Lobby)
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

            NextGameState = PreviousGameState;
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

        /*
         * Go to the previous game state.
         */
        public void GoToPreviousGameState()
        {
            NextGameState = PreviousGameState;
        }

        /*
         * Win game
         * @param winner: 0 for team 0, 1 for team 1
         */
        public void WinGame(int winnerIndex)
        {
            if (GameState.IsTutorial()) {
                this.EnterLobby();
            } else {
                NextGameState = GameState.GameOver;
                SoundManager.PlayGameOverSound();
                WinnerIndex = winnerIndex;
            }

        }
    }
}
