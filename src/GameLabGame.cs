using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using Myra;
using Myra.Graphics2D.UI;
using System.IO;

namespace GameLab
{
    public class GameLabGame : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatchWrapper _spriteBatch;

        public Building[,] Map { get; set; }

        public static readonly float GlobalScale = 0.75f;
        public readonly int SquareSize = (int)(200 * GlobalScale);
        public readonly int MapWidth = 6;
        public readonly int MapHeight = 5;

        Player _player;
        private bool _isMainMenu = true;
        private Desktop _desktop;
        private MenuItem _startGameMenuItem;
        private MenuItem _exitGameMenuItem;

        public GameLabGame()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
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
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatchWrapper(this, GraphicsDevice);

            Art.LoadContent(this, Content);

            // Load the main menu content
            MyraEnvironment.Game = this;

            var panel = new Panel();

            VerticalMenu menu = new VerticalMenu{
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            _startGameMenuItem = new MenuItem 
            {
                Text = "Start Game",
            };
            _startGameMenuItem.Selected += (sender, args) =>
            {
                _isMainMenu = false;
            };
            _exitGameMenuItem = new MenuItem 
            {
                Text = "Exit Game",
            };
            _exitGameMenuItem.Selected += (sender, args) =>
            {
                Exit();
            };
            menu.Items.Add(_startGameMenuItem);
            menu.Items.Add(_exitGameMenuItem);
            panel.Widgets.Add(menu);
            _desktop = new Desktop();
            _desktop.Root = panel;
        }

        protected override void Update(GameTime gameTime)
        {
            if (_isMainMenu)
            {
                //do nothing
            }
            else
            {
                if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                    _isMainMenu = true;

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
            GraphicsDevice.Clear(Color.Black);

            if (_isMainMenu)
            {
                //_desktop.Bounds = new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
                _desktop.Render();
                return;
            }
            else
            {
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

