using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
        private bool _rlMode; //skip everything not required for bot training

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

        // Render targets
        public RenderTarget2D SceneRenderTarget { get; private set; }
        public RenderTarget2D BlurRenderTarget { get; private set; }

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
            _rlMode = false;
            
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
            if(true) {
                _graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
                _graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
                _graphics.IsFullScreen = true;
            } else {
                _graphics.PreferredBackBufferWidth = 960;
                _graphics.PreferredBackBufferHeight = 540;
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
            _previousGameState = GameState.NotStarted;
            GameState = GameState.NotStarted;
            if(_rlMode) {
                NextGameState = GameState.InGame;
            } else {
                NextGameState = GameState.MainMenu;
            }

            AllPlayerInput.Initialize(_rlMode);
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
            Players[0] = new Player(PlayerIndex.One, Team0, this, _graphics.GraphicsDevice, _rlMode);
            Players[1] = new Player(PlayerIndex.Two, Team0, this, _graphics.GraphicsDevice, _rlMode);
            Players[2] = new Player(PlayerIndex.Three, Team1, this, _graphics.GraphicsDevice, _rlMode);
            Players[3] = new Player(PlayerIndex.Four, Team1, this, _graphics.GraphicsDevice, _rlMode);

            if(_rlMode) {
                _rlServer = new RLServer(ConfigurationManager.GetConfig().RLServer.Port, new[] { Players[2], Players[3]});
            }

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
            SoundManager.LoadContent(Content, _rlMode);

            // Render targets
            int width = GraphicsDevice.PresentationParameters.BackBufferWidth;
            int height = GraphicsDevice.PresentationParameters.BackBufferHeight;

            SceneRenderTarget = new RenderTarget2D(
                GraphicsDevice, width, height
            );
            BlurRenderTarget = new RenderTarget2D(
                GraphicsDevice, width, height
            );

            // UI
            UI.Initialize();
        }

        protected override void Update(GameTime gameTime)
        {

            if(_rlMode) { // has to be the last thing to observe
                _rlServer.UpdateBotMovement(GameState);
            }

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
                DrawOrder(gameTime);

                World.Step((float)gameTime.ElapsedGameTime.TotalSeconds);
                UpdateWin(gameTime);
            }
            if(_rlMode) { // has to be the last thing to observe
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

            if(CurrentMapManager == null)
            {
                UI.Draw();
                return;
            }

            var spriteBatch = CurrentMapManager.SpriteBatch;

            spriteBatch.BeginDrawing(GameState == GameState.GameOver);
            CurrentMapManager.Draw(gameTime);

            spriteBatch.DepthBegin();
            
            DrawNPCs(spriteBatch, gameTime);
            DrawPlayers(spriteBatch, gameTime);
            CurrentMapManager.DrawPowerups(gameTime);
            CurrentMapManager.DrawDropped(gameTime); 
            PlayerInfo.Draw(spriteBatch, gameTime);
             
            spriteBatch.End();

            spriteBatch.EndDrawing();
            spriteBatch.Begin();
            PlayerInfo.Draw(spriteBatch, gameTime); 
            spriteBatch.End();
            spriteBatch.Begin();
            UI.Draw();
            spriteBatch.End();

            base.Draw(gameTime);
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
        private void DrawOrder(GameTime gameTime)
        {
            List<object> rawList= new List<object>();
            foreach (var player in Players)
            {
                rawList.Add(player);

                foreach (var item in (CurrentMapManager.DroppedItems))
                {
                    if (System.Numerics.Vector2.Distance(player.Position.ToNumerics(), item.Position.ToNumerics()) < 10)
                    {

                        rawList.Add(item);
                    }
                }
                
                foreach (var item in CurrentMapManager.PowerUpsToCollect)
                {
                    
                    if (Vector2.Distance(player.Position.ToNumerics(), item.Location.ToNumerics())<10)
                    {

                        rawList.Add(item);
                    }
                }

                
                Sort(rawList);
                rawList.Clear();
            }

             return ;
        }
        
        private void Sort(List<object> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                int swap = i;
                for (int j = i + 1; j < list.Count; j++)
                {
                    NPC firstNPC = list[i] as NPC;
                    Player firstPlayer = list[i]  as Player;
                    DroppedItem firstDroppedItem = list[i] as DroppedItem;
                    PowerUpToCollect firstPowerUp = list[i] as PowerUpToCollect;
                    
                    NPC secondNPC = list[j] as NPC;
                    Player secondPlayer = list[j] as Player;
                    DroppedItem secondDroppedItem = list[j] as DroppedItem;
                    PowerUpToCollect secondPowerUp = list[j] as PowerUpToCollect;

                  //  float ivec= (firstNPC==null)?(firstPlayer==null)?(firstDroppedItem==null)?firstPowerUp.Location.Y+5:firstDroppedItem.Position.Y+5:firstPlayer.Position.Y:firstNPC.Position.Y;
                  //  float jvec= secondNPC==null?secondPlayer==null?secondDroppedItem==null?secondPowerUp.Location.Y+5:secondDroppedItem.Position.Y+5:secondPlayer.Position.Y:secondNPC.Position.Y;  
                    float ivec = 0;
                    if (firstNPC != null) ivec = firstNPC.Position.Y;
                    else if (firstPlayer != null) ivec = firstPlayer.Position.Y;
                    else if (firstDroppedItem != null) ivec = firstDroppedItem.Position.Y+5;
                    else if (firstPowerUp != null) ivec = firstPowerUp.Location.Y + 5; //to account for the size if the chest 

                    float jvec = 0;
                    if (secondNPC != null) jvec = secondNPC.Position.Y;
                    else if (secondPlayer != null) jvec = secondPlayer.Position.Y;
                    else if (secondDroppedItem != null) jvec = secondDroppedItem.Position.Y+5;
                    else if (secondPowerUp != null) jvec = secondPowerUp.Location.Y + 5; //to account for the size if the chest 
                    if (ivec > jvec)
                    {
                        //it is less effeicient that moving once but it works better ( the update rate is better)
                        swap = j;
                    }
                }
                var temp=list[i];
                list[i] = list[swap];
                list[swap] = temp;
                if (i > 1)
                {
                    
                    NPC thirdNPC = list[i-2] as NPC;
                    Player thirdPlayer = list[i-2]  as Player;
                    DroppedItem thirdDroppedItem = list[i-2] as DroppedItem;
                    PowerUpToCollect thirdPowerUp = list[i-2] as PowerUpToCollect; 
                    
                    NPC secondNPC = list[i-1] as NPC;
                    Player secondPlayer = list[i-1]  as Player;
                    DroppedItem secondDroppeditem = list[i-1] as DroppedItem;
                    PowerUpToCollect secondPowerUp = list[i-1] as PowerUpToCollect; 
                    
                    NPC firstNPC = list[i] as NPC;
                    Player firstPlayer = list[i]  as Player;
                    DroppedItem firstDroppedItem = list[i] as DroppedItem;
                    PowerUpToCollect firstPowerUp = list[i] as PowerUpToCollect;
                    

                    if (secondPlayer != null)
                    {
                        if (thirdDroppedItem != null && firstDroppedItem != null)
                        {
                            secondPlayer.layer= thirdDroppedItem.layer/2+firstDroppedItem.layer/2; 
                        }
                        
                        if (thirdPowerUp != null && firstDroppedItem != null)
                        {
                            secondPlayer.layer= thirdPowerUp.layer/2+firstDroppedItem.layer/2; 
                        }
                        if (thirdDroppedItem != null && firstPowerUp != null)
                        {
                            secondPlayer.layer= thirdPowerUp.layer/2+firstPowerUp.layer/2; 
                        }
                        if (thirdPowerUp != null && firstPowerUp != null)
                        {
                            secondPlayer.layer= thirdPowerUp.layer/2+firstPowerUp.layer/2; 
                        }
                    }

                    if (thirdPlayer != null)
                    {
                        if (secondDroppeditem != null)
                        {
                            thirdPlayer.layer = secondDroppeditem.layer - 0.0001F; 
                        }

                        if (secondPowerUp != null)
                        {
                            thirdPlayer.layer= secondPowerUp.layer - 0.0001F;
                        }
                       
                    }

                    if (firstPlayer != null)
                    {
                        if (secondDroppeditem != null)
                        {
                            firstPlayer.layer= secondDroppeditem.layer + 0.0001F;
                        }

                        if (secondPowerUp != null)
                        {
                            firstPlayer.layer= secondPowerUp.layer + 0.0001F;
                        }
                    }
                   
                    
                   


                }
                else if (i > 0)
                {
                    NPC secondNPC = list[i-1] as NPC;
                    Player secondPlayer = list[i-1]  as Player;
                    DroppedItem secondDroppeditem = list[i-1] as DroppedItem;
                    PowerUpToCollect secondPowerUp = list[i-1] as PowerUpToCollect; 
                    
                    NPC npc = list[i] as NPC;
                    Player firstPlayer = list[i]  as Player;
                    DroppedItem firstDroppedItem = list[i] as DroppedItem;
                    PowerUpToCollect firstPowerUp = list[i] as PowerUpToCollect;

                    if (secondPlayer != null && firstDroppedItem != null)
                    {
                        secondPlayer.layer=firstDroppedItem.layer+0.0001f;
                    }
                    if (firstPlayer!= null && secondDroppeditem != null)
                    {
                        firstPlayer.layer=secondDroppeditem.layer-0.0001f;
                    }
                    
                    if (secondPlayer != null && firstPowerUp!= null)
                    {
                        secondPlayer.layer=firstPowerUp.layer+0.0001f;
                    }

                    if (secondPowerUp != null && firstPlayer != null)
                    {
                        firstPlayer.layer=secondPowerUp.layer-0.0001f;  
                    }
                   
                }


                    
            }
            return;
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

        /*
         * Win game
         * @param winner: 0 for team 0, 1 for team 1
         */
        public void WinGame(int winnerIndex)
        {
            if (GameState == GameState.Tutorial) {
                this.EnterLobby();
            } else {
                NextGameState = GameState.GameOver;
                WinnerIndex = 0;
            }

        }
    }
}
