using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Threading;

namespace GameLab
{
    public class GameLabGame : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatchWrapper _spriteBatch;

        public Building[,] Map { get; set; }

        public static readonly float GlobalScale = 1;
        public readonly int MapWidth = 30;
        public readonly int MapHeight = 16;
        public int SquareSize { get; private set; }

        Player[] _players;
        Effect[] _playerSpriteEffects;

        private UI _ui;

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
            // Get screen size
            int screenWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            int screenHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;

            // Calculate square size based on screen size
            SquareSize =
                (int)(Math.Min(
                    screenWidth / (MapWidth + 2),
                    screenHeight / (MapHeight + 2)
                ) * GlobalScale);
            _graphics.PreferredBackBufferWidth = MapWidth * SquareSize;
            _graphics.PreferredBackBufferHeight = MapHeight * SquareSize;
            _graphics.ApplyChanges();

            ItemDrawer.ITEM_ICON_HEIGHT = (int)(SquareSize * 0.25f);

            ConfigurationManager.Initialize();
            WorkshopConfigManager.Initialize();

            Team team = new Team(0);
            _players = new Player[2];
            _players[0] = new Player(PlayerIndex.One, team, this, _graphics.GraphicsDevice);
            _players[1] = new Player(PlayerIndex.Two, team, this, _graphics.GraphicsDevice);

            float _width = _graphics.GraphicsDevice.Viewport.Width;
            float _height = _graphics.GraphicsDevice.Viewport.Height;

            //int _numSquaresX = (int)(_width - SquareSize) / SquareSize; this was reserving space for inventory
            int _numSquaresX = (int)_width / SquareSize;
            int _numSquaresY = (int)_height / SquareSize;

            Console.WriteLine(_numSquaresX + " and " + _numSquaresY);

            Random random = new Random();

            // Map = new Building[_numSquaresY, _numSquaresX];
            Map = MapCreator.CreateMap(this);

            for (int i = 0; i < _numSquaresY; i++)
            {
                for (int j = 0; j < _numSquaresX; j++)
                {
                    if (i == 0 && j == 1)
                    {
                        Map[i, j] = new Workshop(
                            this,
                            j,
                            i,
                            WorkshopConfigManager.GetConfig(WorkshopType.Cooper)
                        );
                    }
                    else if (i == 0 && j == 2)
                    {
                        Map[i, j] = new ItemSourceBuilding(
                            this,
                            j,
                            i,
                            1,
                            1,
                            Item.Wood
                        );
                    }
                    else if (i == 0 && j == 3)
                    {
                        Map[i, j] = new ItemSourceBuilding(
                            this,
                            j,
                            i,
                            1,
                            1,
                            Item.Iron
                        );
                    }
                    else if (i == _numSquaresY - 1 && j == _numSquaresX - 1)
                    {
                        Map[i, j] = new Ship(
                            this,
                            j,
                            i,
                            ConfigurationManager.GetConfig()
                        );
                    }
                    else
                    {
                        // Map[i, j] = new Path(
                        //     this,
                        //     j,
                        //     i,
                        //     1,
                        //     1
                        // );
                    }
                }
            }

            // Create NPCs
            NPCs = new NPC[ConfigurationManager.GetConfig().NPC.NumNPCs];

            // Find a random location for the NPC that is not solid
            for (int i = 0; i < NPCs.Length; i++)
            {
                int x = random.Next(_numSquaresX);
                int y = random.Next(_numSquaresY);

                while (Map[y, x].Solid)
                {
                    x = random.Next(_numSquaresX);
                    y = random.Next(_numSquaresY);
                }

                NPCs[i] = new NPC(
                    this,
                    new Vector2(
                        x * SquareSize + SquareSize / 2,
                        y * SquareSize + SquareSize / 2
                    )
                );
            }

            base.Initialize();

            _ui.ShowMainMenu();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatchWrapper(this, GraphicsDevice);

            Art.LoadContent(this, Content);

            //Call the UI's load function. This loads/prepares all UI.
            _ui.Load();

            _playerSpriteEffects = new Effect[2];
            _playerSpriteEffects[0] = null;
            _playerSpriteEffects[1] = Content.Load<Effect>("Shader");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                _ui.ShowMainMenu();
            }

            ConfigurationManager.Update();
            WorkshopConfigManager.Update();

            foreach (Player player in _players)
            {
                player.Update(gameTime);
            }

            if (_ui.GetIsInGame())
            {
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
            if (_ui.GetIsInGame())
            {
                GraphicsDevice.Clear(Color.White);

                _spriteBatch.Begin();

                for (int i = 0; i < Map.GetLength(0); i++)
                {
                    for (int j = 0; j < Map.GetLength(1); j++)
                    {
                        Vector2 position = new Vector2(j, i) * SquareSize;
                        _spriteBatch.Draw(
                            Art.Water,
                            new Rectangle(
                                (int)position.X,
                                (int)position.Y,
                                SquareSize,
                                SquareSize
                            ),
                            Color.White
                        );
                    }
                }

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
                    /*player.DrawInventory(
                        _spriteBatch,
                        new Vector2(
                            _graphics.GraphicsDevice.Viewport.Width - SquareSize,
                            100
                        )
                    );*/

                    player.Draw(_spriteBatch, _playerSpriteEffects[playerIndex]);
                    playerIndex++;
                }

                _spriteBatch.End();

                base.Draw(gameTime);
            }
            else
            {
                GraphicsDevice.Clear(Color.Black);
            }

            _ui.Draw();
        }

        public Player[] GetPlayers()
        {
            return _players;
        }
    }
}

