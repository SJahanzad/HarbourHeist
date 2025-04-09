using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using nkast.Aether.Physics2D.Dynamics;
using AetherPhysics = nkast.Aether.Physics2D.Common;
using System;
using System.Collections.Generic;
using System.Linq;


namespace GameLab
{
    public class GameLabGame : Game
    {
        public GraphicsDeviceManager _graphics { get; private set; }
        
        // Maps (derived from tiled map)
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

        // Teams
        public Team Team0 { get; set; }
        public Team Team1 { get; set; }
        // Players
        public Player[] Players { get; private set; }
        // UI
        public UI UI { get; set; }
        public GameState GameState { get; set; }
        public int WinnerIndex { get; set; }
        // NPCs
        public NPC[] NPCs { get; private set; }
        public bool lobbyDone;

        public World World { get; private set; }

        // Dropped items
        public List<DroppedItem> DroppedItems { get; set; } = new List<DroppedItem>();

        // Power-ups
        public List<PowerUpToCollect> PowerUpsToCollect { get; set; } = new List<PowerUpToCollect>();
        public PowerUpToCollect[] FixedPowerUpsToCollect { get; set; } = new PowerUpToCollect[2];

        private Dictionary<Item, int> SharedOrderList;

        //Animations
        public List<Animation> Animations { get; set; }

        // All characters that collide
        public IEnumerable<MovingCharacter> CollidingCharacters
        {
            get
            {
                foreach (Player player in Players)
                {
                    yield return player;
                }

                foreach (NPC npc in NPCs)
                {
                    yield return npc;
                }
            }
        }

        PlayerInfo PlayerInfo { get; set; }

        public GameLabGame()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            UI = new UI(this);
            PlayerInfo = new PlayerInfo(this);
            Animations = new();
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
            // _graphics.IsFullScreen = true;
            _graphics.ApplyChanges();
            _graphics.HardwareModeSwitch = true;
            _graphics.ApplyChanges();

            lobbyDone = false;
            GameState = GameState.MainMenu;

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

            /* Find a random location for the NPC that is not solid
            Random random = new Random();
            for (int i = 0; i < NPCs.Length; i++)
            {
                int x = random.Next(numSquaresX);
                int y = random.Next(numSquaresY);
                            while (MainMap[y, x].Solid)
                {
                    x = random.Next(numSquaresX);
                    y = random.Next(numSquaresY);
                }
                            NPCs[i] = new NPC(
                    this,
                    new Vector2(
                        x * SquareSize + SquareSize / 2,
                        y * SquareSize + SquareSize / 2
                     )
                 );
            }*/

            SoundManager.LoadContent(Content);

            UI.Initialize();
        }
        private void UpdatePowerups(GameTime gameTime)
        {
            var config = ConfigurationManager.GetConfig();
            // Manage power-ups: remove despawned power-ups, add new power-ups
                PowerUpsToCollect.RemoveAll(p => p.CurrentState != PowerUpToCollect.State.OnFloor);
                if (PowerUpsToCollect.Count < config.PowerUp.MaxPowerUpsOnMap)
                {
                    Random random = new Random();

                    if (random.NextDouble() < config.PowerUp.SpawnsPerSecond * gameTime.ElapsedGameTime.TotalSeconds)
                    {
                        // TODO: Despawn power-ups when switching map
                        PowerUpsToCollect.Add(new PowerUpToCollect(this, gameTime));
                    }
                }
                if (GameState == GameState.Tutorial && CurrentMapManager != null && CurrentMapManager.FixedPowerupLocations != null) {
                    for (int i = 0; i < CurrentMapManager.FixedPowerupLocations.Length; i++) {
                        if (FixedPowerUpsToCollect[i] == null || FixedPowerUpsToCollect[i].CurrentState != PowerUpToCollect.State.OnFloor) {
                            FixedPowerUpsToCollect[i] = new PowerUpToCollect(this, gameTime, CurrentMapManager.FixedPowerupLocations[i]);
                            PowerUpsToCollect.Add(FixedPowerUpsToCollect[i]);
                        }
                    }
                }

                // Update power-ups
                foreach (PowerUpToCollect powerUp in PowerUpsToCollect)
                {
                    powerUp.Update(gameTime);
                }
        }
        private void UpdateDropped(GameTime gameTime)
        {
            var config = ConfigurationManager.GetConfig();
            // Update dropped items
            foreach (DroppedItem droppedItem in DroppedItems)
            {
                droppedItem.Update(gameTime);
            }
            // Manage dropped items: remove despawned and picked up items
            DroppedItems.RemoveAll(d => d.CurrentState != DroppedItem.State.Present);
        }
        private void UpdateAnimations(GameTime gameTime)
        {
            foreach (Animation anim in Animations)
            {
                anim.Update(gameTime);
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
                SoundManager.MenuMusicPlaying = true;
            }
            
            if (shouldPlayMenuMusic && !SoundManager.MenuMusicPlaying)
            {
                SoundManager.StopMusic();
                SoundManager.PlayMusic("inGame_theme");
                SoundManager.GameMusicPlaying = true;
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
                    GameState = GameState.Lobby;
                    CurrentMapManager.ActivateMap();
                } else {
                    GameState = GameState.GameOver;
                    WinnerIndex = 0;
                    lobbyDone = false;
                }
            }
            else if(ship1.IsReady)
            {
                if (GameState == GameState.Tutorial) {
                    GameState = GameState.Lobby;
                    CurrentMapManager.ActivateMap();
                } else {
                    GameState = GameState.GameOver;
                    WinnerIndex = 1;
                    lobbyDone = false;
                }
            }
        }
        protected override void Update(GameTime gameTime)
        {
            var config = ConfigurationManager.GetConfig();
            ConfigurationManager.Update(gameTime);
            WorkshopConfigManager.Update(gameTime);

            if (
                GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed ||
                GamePad.GetState(PlayerIndex.Two).Buttons.Start == ButtonState.Pressed ||
                GamePad.GetState(PlayerIndex.Three).Buttons.Start == ButtonState.Pressed ||
                GamePad.GetState(PlayerIndex.Four).Buttons.Start == ButtonState.Pressed ||
                Keyboard.GetState().IsKeyDown(Keys.Escape)
            )
            {
                GameState = GameState.MainMenu;
            }

            UI.Update();
            UpdateMusic(gameTime);

            if (CurrentMapManager == null) return;

            CurrentMapManager.Update(gameTime);;
            WorkshopConfigManager.Update(gameTime);              
            UpdatePlayers(gameTime);
            UpdateNPCs(gameTime);
            UpdateDropped(gameTime);
            UpdatePowerups(gameTime);
            World.Step((float)gameTime.ElapsedGameTime.TotalSeconds);
            base.Update(gameTime);
            UpdateWin();
        }

        private void DrawPowerups(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            // Draw power-ups
            foreach (PowerUpToCollect powerUp in PowerUpsToCollect)
            {
                powerUp.Draw(gameTime, spriteBatch);
            }
        }
        private void DrawDropped(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            // Draw dropped items
            foreach (DroppedItem droppedItem in DroppedItems)
            {
                droppedItem.Draw(spriteBatch);
            }
        }
        private void DrawAnimations(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            foreach(Animation anim in Animations)
            {
                anim.Draw(SpriteBatchWrapper, gameTime);
            }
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
            DrawPowerups(spriteBatch, gameTime);
            DrawDropped(spriteBatch, gameTime);
            DrawPlayers(spriteBatch, gameTime);
            DrawAnimations(spriteBatch, gameTime);
            PlayerInfo.Draw(spriteBatch, gameTime);

            base.Draw(gameTime);
            spriteBatch.End();
            UI.Draw();
        }

        // To ensure players don't take items from the lobby to the game:
        public void ClearPlayerInventory() {
            foreach (Player player in Players){
                player.ClearInventory();
            }
        }

        public void AddAnimation(Animation animation)
        {
            Animations.Add(animation);
        }

        public void RemoveAnimation(Animation animation)
        {
            Animations.Remove(animation);
        }
    }
}