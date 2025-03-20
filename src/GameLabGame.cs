using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using MonoGame.Extended.Tiled;
using MonoGame.Extended.Tiled.Renderers;
using MonoGame.Extended;
using MonoGame.Extended.ViewportAdapters;

namespace GameLab
{
    public class GameLabGame : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatchWrapper _spriteBatch;

        // Tiled map
        TiledMap _tiledMap;
        TiledMapRenderer _tiledMapRenderer;
        private OrthographicCamera _camera;
        public readonly int SquareSize = 32;

        // Logical map (derived from tiled map)
        public Building[,] Map { get; set; }

        // Players
        Player[] _players;

        // Shaders
        Effect[] _playerSpriteEffects;

        // UI
        private UI _ui;

        // NPCs
        public NPC[] NPCs { get; private set; }

        public GameLabGame()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _ui = new UI(this);
        }

        protected override void Initialize()
        {
            // TODO: Re-evaluate this
            ItemDrawer.ITEM_ICON_HEIGHT = (int)(SquareSize * 0.25f);

            // Load configuration files
            ConfigurationManager.Initialize();
            WorkshopConfigManager.Initialize();

            // Create teams
            Team team = new Team(0);
            _players = new Player[2];
            _players[0] = new Player(PlayerIndex.One, team, this, _graphics.GraphicsDevice);
            _players[1] = new Player(PlayerIndex.Two, team, this, _graphics.GraphicsDevice);

            // Set screen size
            _graphics.PreferredBackBufferWidth = 1280 * 3 / 2;
            _graphics.PreferredBackBufferHeight = 720 * 3 / 2;
            _graphics.ApplyChanges();

            base.Initialize();

            _ui.ShowMainMenu();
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
                            _players[0].Location = new Vector2(obj.Position.X, obj.Position.Y);
                            break;
                        case "spawn2":
                            _players[1].Location = new Vector2(obj.Position.X, obj.Position.Y);
                            break;
                    }
                }

            }


            // Create sprite batch
            _spriteBatch = new SpriteBatchWrapper(this, GraphicsDevice, _camera);

            // Create logical map
            TiledHelper tiledHelper = new TiledHelper("map");
            Map = tiledHelper.ComputeMap(this, _tiledMap);

            // Load all art
            Art.LoadContent(this, Content);

            //Call the UI's load function. This loads/prepares all UI.
            _ui.Load();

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

                while (Map[y, x].Solid)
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

            // Set shader for tile
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                _ui.ShowMainMenu();
            }

            ConfigurationManager.Update();
            WorkshopConfigManager.Update();

            if (_ui.GetIsInGame())
            {
                _tiledMapRenderer.Update(gameTime);

                // Update players
                foreach (Player player in _players)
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

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            
            if (_ui.GetIsInGame())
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

                // Draw player inventory
                int playerIndex = 0;
                foreach (Player player in _players)
                {
                    player.DrawInventory(
                        _spriteBatch,
                        new Vector2(
                            _graphics.GraphicsDevice.Viewport.Width - SquareSize,
                            100
                        )
                    );

                    player.Draw(_spriteBatch, _playerSpriteEffects[playerIndex]);
                    playerIndex++;
                }

                _spriteBatch.End();

                base.Draw(gameTime);
            }

            _ui.Draw();
        }

        // TODO: Use C# properties instead
        public Player[] GetPlayers()
        {
            return _players;
        }
    }
}

