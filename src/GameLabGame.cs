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
        private SpriteBatchWrapper _spriteBatch;

        private bool _menuMusicPlaying = false;
        private bool _inGamePlaying = false;

        // Tiled map
        TiledMap _tiledMap;
        TiledMapRenderer _tiledMapRenderer;
        private OrthographicCamera _camera;
        public readonly int SquareSize = 32;

        // Logical map (derived from tiled map)
        private Building[,] LobbyMap { get; set; }
        private Building[,] MainMap { get; set; }
        public Building[,] Map
        {
            get { 
                return GameState == GameState.Lobby ? LobbyMap : MainMap;
            }
        }

        // Teams
        public Team TeamRed {get; set;}
        public Team TeamBlue {get; set; }

        // Players
        public Player[] Players { get; private set; }

        // Shaders
        Effect[] _playerSpriteEffects;
        // UI
        public UI UI { get; set; }
        public GameState GameState { get; set; }
        
        public  WinCondition winCondition{ get; set; }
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
            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
            _graphics.ApplyChanges();
            
            //init
           
            
            
            //Call the UI's load function. This loads/prepares all UI.
            UI.Initialize();

            base.Initialize();
        }

        public void PrepareGame()
        {
            //Set the initial GameState to MainMenu and prepare the lobby

            if (!lobbyDone)
            {
                GameState = GameState.Lobby;
            }
            else
            {
                GameState = GameState.InGame;
            }
        }

        protected override void LoadContent()
        {
            // Load map
            _tiledMap = Content.Load<TiledMap>("map/map");
            _tiledMap.GetLayer("prototype").Opacity = 0;
            _tiledMap.GetLayer("buildings").Opacity = 0;
            _tiledMapRenderer = new TiledMapRenderer(GraphicsDevice, _tiledMap);

            // Get map width and height
            var mapLayer = _tiledMap.GetLayer<TiledMapTileLayer>("map");
            var prototypeLayer = _tiledMap.GetLayer<TiledMapTileLayer>("prototype");

            var mapWidth = (mapLayer.Width - 1) * mapLayer.TileWidth;
            var mapHeight = (mapLayer.Height - 1) * mapLayer.TileHeight;

            lobbyDone = false;
            PrepareGame();

            var numSquaresX = prototypeLayer.Width;
            var numSquaresY = prototypeLayer.Height;

            // Set camera zoom and position
            var viewportAdapter = new BoxingViewportAdapter(
                Window,
                GraphicsDevice,
                mapWidth,
                mapHeight
            );
            _camera = new OrthographicCamera(viewportAdapter);
            _camera.LookAt(new Vector2(
                _tiledMap.WidthInPixels / 2,
                _tiledMap.HeightInPixels / 2
            ));

            // Read in object layer
            var objectLayer = _tiledMap.GetLayer<TiledMapObjectLayer>("objects");

            foreach (var obj in objectLayer.Objects)
            {
                if (obj.Properties.ContainsKey("Name"))
                {
                    var name = obj.Properties["Name"];

                    switch (name)
                    {
                        case "spawn1":
                            Players[0].Location = new Vector2(obj.Position.X, obj.Position.Y);
                            break;
                        case "spawn2":
                            Players[1].Location = new Vector2(obj.Position.X, obj.Position.Y);
                            break;
                    }
                }
            }


            // Create sprite batch
            _spriteBatch = new SpriteBatchWrapper(this, GraphicsDevice, _camera);

            // Create logical map
            TiledHelper tiledHelper = new TiledHelper("map");
            MainMap = tiledHelper.ComputeMap(this, _tiledMap);

            // Create lobby map
            LobbyMap = new Building[mapWidth, mapHeight];

            for (int i = 0; i < LobbyMap.GetLength(0); i++)
            {
                for (int j = 0; j < LobbyMap.GetLength(1); j++)
                {
                    LobbyMap[i, j] = new Path(this, j, i, 1, 1);
                }
            }

            // Load all art
            Art.LoadContent(this, Content);

            // Load shaders
            _playerSpriteEffects = new Effect[2];
            _playerSpriteEffects[0] = null;
            _playerSpriteEffects[1] = Content.Load<Effect>("Shader");

            // Create NPCs
            NPCs = new NPC[ConfigurationManager.GetConfig().NPC.NumNPCs];

            // Find a random location for the NPC that is not solid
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
            }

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

            if (GameState == GameState.InGame)
            {
                if (_menuMusicPlaying)
                {
                    SoundManager.StopMusic();
                    _menuMusicPlaying = false;
                } else if (!_inGamePlaying)
                {
                    SoundManager.PlayMusic("inGame_theme");
                    _inGamePlaying = true;
                }
                ConfigurationManager.Update();
                WorkshopConfigManager.Update();

                _tiledMapRenderer.Update(gameTime);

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

                // Update buildings
                for (int i = 0; i < Map.GetLength(0); i++)
                {
                    for (int j = 0; j < Map.GetLength(1); j++)
                    {
                        Map[i, j].Update(gameTime);
                    }
                }
            }
            else if (GameState == GameState.Lobby)
            {
                if (_inGamePlaying)
                {
                    SoundManager.StopMusic();
                    _menuMusicPlaying = false;
                }else if (!_menuMusicPlaying) {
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

            if (GameState == GameState.InGame)
            {

                _tiledMapRenderer.Draw(_camera.GetViewMatrix());

                _spriteBatch.Begin();

                // Draw buildings
                for (int i = 0; i < Map.GetLength(0); i++)
                {
                    for (int j = 0; j < Map.GetLength(1); j++)
                    {
                        Map[i, j].Draw(gameTime, _spriteBatch);
                    }
                }

                // Draw NPCs
                for (int i = 0; i < NPCs.Length; i++)
                {
                    NPCs[i].Draw(_spriteBatch);
                }

                // Draw player
                int playerIndex = 0;
                foreach (Player player in Players)
                {
                    player.Draw(_spriteBatch, _playerSpriteEffects[playerIndex]);
                    playerIndex++;
                }

                _spriteBatch.End();

                base.Draw(gameTime);
            }
            else if (GameState == GameState.Lobby)
            {

                GraphicsDevice.Clear(Color.White);
                _spriteBatch.Begin();

                // Draw player
                int playerIndex = 0;
                foreach (Player player in Players)
                {
                    player.Draw(_spriteBatch, _playerSpriteEffects[playerIndex]);
                    playerIndex++;
                }

                _spriteBatch.End();

            }

            if (winCondition.Win())
            {
                Team win = winCondition.WinTeam();
            }
                
            UI.Draw();
        }
    }
}

