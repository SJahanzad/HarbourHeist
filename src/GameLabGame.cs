using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using Myra;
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

        Player _player;
        private UI _ui;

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
            Console.WriteLine(SquareSize);
            Console.WriteLine(_graphics.GraphicsDevice.Viewport.Width);
            Console.WriteLine(_graphics.GraphicsDevice.Viewport.Height);
            _graphics.PreferredBackBufferWidth = MapWidth * SquareSize;
            _graphics.PreferredBackBufferHeight = MapHeight * SquareSize;
            _graphics.ApplyChanges();

            ConfigurationManager.Initialize();
            WorkshopConfigManager.Initialize();

            Team team = new Team(0);
            _player = new Player(PlayerIndex.One, team, this);

            float _width = _graphics.GraphicsDevice.Viewport.Width;
            float _height = _graphics.GraphicsDevice.Viewport.Height;

            int _numSquaresX = (int)(_width - SquareSize) / SquareSize;
            int _numSquaresY = (int)_height / SquareSize;

            Map = new Building[_numSquaresY, _numSquaresX];

            Random random = new Random();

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
                        Map[i, j] = new Path(
                            this,
                            j,
                            i,
                            1,
                            1
                        );
                    }
                }
            }
            _player.Initialize(_graphics.GraphicsDevice);

            base.Initialize();

            _ui.showMainMenu();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatchWrapper(this, GraphicsDevice);

            Art.LoadContent(this, Content);

            _ui.Load();
        }

        protected override void Update(GameTime gameTime)
        {
            if (_ui.isMainMenu || _ui.isOptions)
            {
                if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                {
                    _ui.isMainMenu = false;
                    Thread.Sleep(100); //ugly hack until we fix key down vs key press (currently spams the menu open/close)
                }
            }
            else
            {
                if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                {
                    _ui.isMainMenu = true;
                    Thread.Sleep(100);//ugly hack until we fix key down vs key press (currently spams the menu open/close)
                }

                ConfigurationManager.Update();
                WorkshopConfigManager.Update();

                _player.Update(gameTime);

                for (int i = 0; i < Map.GetLength(0); i++)
                {
                    for (int j = 0; j < Map.GetLength(1); j++)
                    {
                        Map[i, j].Update(gameTime);
                    }
                }

                base.Update(gameTime);
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            if(_ui.isMainMenu || _ui.isOptions)
            {
                GraphicsDevice.Clear(Color.Black);
                _ui.Draw();
            }
            else
            {
                GraphicsDevice.Clear(Color.White);

                _spriteBatch.Begin();

                for (int i = 0; i < Map.GetLength(0); i++)
                {
                    for (int j = 0; j < Map.GetLength(1); j++)
                    {
                        Map[i, j].Draw(gameTime, _spriteBatch);
                    }
                }

                // Draw player inventory
                _player.DrawInventory(
                    _spriteBatch,
                    new Vector2(
                        _graphics.GraphicsDevice.Viewport.Width - SquareSize,
                        100
                    )
                );

                _player.Draw(_spriteBatch);

                _spriteBatch.End();

                base.Draw(gameTime);
            }
        }
    }
}

