using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using MonoGame.Extended.Tiled;
using MonoGame.Extended.Tiled.Renderers;
using MonoGame.Extended;
using MonoGame.Extended.ViewportAdapters;
using System.Collections.Generic;

namespace GameLab
{
    public class GameLabGame : Game
    {
        private GraphicsDeviceManager _graphics;

        private bool _menuMusicPlaying = false;
        private bool _inGamePlaying = false;

        // Maps (derived from tiled map)
        public readonly int SquareSize = 32;

        private MapManager LobbyMapManager { get; set; }
        private MapManager MainMapManager { get; set; }
        public MapManager? CurrentMapManager
        {
            get
            {
                if (GameState == GameState.Lobby)
                {
                    return LobbyMapManager;
                }
                else if (GameState == GameState.InGame)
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
        public Team TeamRed { get; set; }
        public Team TeamBlue { get; set; }

        // Players
        public Player[] Players { get; private set; }

        // Shaders
        Effect[] _playerSpriteEffects;
        // UI
        public UI UI { get; set; }
        public GameState GameState { get; set; }

        public WinCondition winCondition { get; set; }
        // NPCs
        public NPC[] NPCs { get; private set; }
        public bool lobbyDone;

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

        public GameLabGame()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            UI = new UI(this);
        }

        protected override void Initialize()
        {
            // TODO: Re-evaluate this
            ItemDrawer.ITEM_ICON_HEIGHT = (int)(SquareSize * 0.25f);
            //init win con
            winCondition = new WinCondition();
            
            // Load configuration files
            ConfigurationManager.Initialize();
            WorkshopConfigManager.Initialize();

            // Create teams
            TeamRed = new Team(0);
            TeamBlue = new Team(1);
            Players = new Player[2];
            Players[0] = new Player(PlayerIndex.One, TeamRed, this, _graphics.GraphicsDevice);
            Players[1] = new Player(PlayerIndex.Two, TeamBlue, this, _graphics.GraphicsDevice);

            // Set screen size
            _graphics.PreferredBackBufferWidth = GraphicsDevice.DisplayMode.Width;
            _graphics.PreferredBackBufferHeight = GraphicsDevice.DisplayMode.Height;
            _graphics.IsFullScreen = true;
            _graphics.ApplyChanges();

            //init
           
            
            
            //Call the UI's load function. This loads/prepares all UI.
            UI.Initialize();

            // Create map managers
            MainMapManager = new MapManager(this, "map");
            LobbyMapManager = new MapManager(this, "lobby");

            base.Initialize();
        }

        public void PrepareGame()
        {
            //Set the initial GameState to MainMenu and prepare the lobby

            if (!lobbyDone)
            {
                GameState = GameState.Lobby;
                CurrentMapManager.ActivateMap();
            }
            else
            {
                GameState = GameState.InGame;
                CurrentMapManager.ActivateMap();
            }
        }

        protected override void LoadContent()
        {
            // Load maps
            MainMapManager.LoadContent(Content, GraphicsDevice, Window);
            LobbyMapManager.LoadContent(Content, GraphicsDevice, Window);

            lobbyDone = false;
            PrepareGame();

            // Load all art
            Art.LoadContent(this, Content);

            // Load shaders
            _playerSpriteEffects = new Effect[2];
            _playerSpriteEffects[0] = null;
            _playerSpriteEffects[1] = Content.Load<Effect>("Shader");

            // Create NPCs
            NPCs = new NPC[ConfigurationManager.GetConfig().NPC.NumNPCs];

            // Find a random location for the NPC that is not solid
            // Random random = new Random();
            // for (int i = 0; i < NPCs.Length; i++)
            // {
            //     int x = random.Next(numSquaresX);
            //     int y = random.Next(numSquaresY);
            //
            //     while (MainMap[y, x].Solid)
            //     {
            //         x = random.Next(numSquaresX);
            //         y = random.Next(numSquaresY);
            //     }
            //
            //     NPCs[i] = new NPC(
            //         this,
            //         new Vector2(
            //             x * SquareSize + SquareSize / 2,
            //             y * SquareSize + SquareSize / 2
            //         )
            //     );
            // }

            // Load UI
            UI.LoadContent();
            UI.ShowMainMenu();

            // Load Sounds
            SoundManager.LoadContent(Content);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                UI.ShowMainMenu();
            }

            if (CurrentMapManager != null)
            {
                CurrentMapManager.Update(gameTime);
            }

            if (GameState == GameState.InGame)
            {
                if (_menuMusicPlaying)
                {
                    SoundManager.StopMusic();
                    _menuMusicPlaying = false;
                }
                else if (!_inGamePlaying)
                {
                    SoundManager.PlayMusic("inGame_theme");
                    _inGamePlaying = true;
                }
                ConfigurationManager.Update();
                WorkshopConfigManager.Update();

                CurrentMapManager.Update(gameTime);

                // Update players
                foreach (Player player in Players)
                {
                    player.Update(gameTime);
                }

                // Update NPCs
                for (int i = 0; i < NPCs.Length; i++)
                {
                    NPCs[i].Update(gameTime);
                }

            }
            else if (GameState == GameState.Lobby)
            {
                if (_inGamePlaying)
                {
                    SoundManager.StopMusic();
                    _menuMusicPlaying = false;
                }
                else if (!_menuMusicPlaying)
                {
                    SoundManager.PlayMusic("menu_theme");
                    _menuMusicPlaying = true;
                }
                foreach (Player player in Players)
                {
                    player.Update(gameTime);
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            if (CurrentMapManager != null)
            {
                CurrentMapManager.Draw(gameTime);
            }


            if (GameState == GameState.InGame)
            {
                var spriteBatch = CurrentMapManager.SpriteBatch;
                spriteBatch.Begin();

                // Draw NPCs
                for (int i = 0; i < NPCs.Length; i++)
                {
                    NPCs[i].Draw(spriteBatch);
                }

                // Draw player
                int playerIndex = 0;
                foreach (Player player in Players)
                {
                    player.Draw(spriteBatch, _playerSpriteEffects[playerIndex]);
                    playerIndex++;
                }

                spriteBatch.End();

                base.Draw(gameTime);
            }
            else if (GameState == GameState.Lobby)
            {
                var spriteBatch = CurrentMapManager.SpriteBatch;
                spriteBatch.Begin();

                // Draw player
                int playerIndex = 0;
                foreach (Player player in Players)
                {
                    player.Draw(spriteBatch, _playerSpriteEffects[playerIndex]);
                    playerIndex++;
                }

                spriteBatch.End();

            }

            if (winCondition.Win())
            {
                Team win = winCondition.WinTeam();
            }

            UI.Draw();
        }
    }
}

