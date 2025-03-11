using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace GameLab
{
    public class GameLabGame : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _texture;

        public bool[,] Solid { get; set; }
        public readonly int SquareSize = 200;

        Player _player;

        public GameLabGame()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _graphics.PreferredBackBufferWidth = 1200;
            _graphics.PreferredBackBufferHeight = 1000;
            _graphics.ApplyChanges();

            Team team = new Team(0);
            _player = new Player(PlayerIndex.One, team);

            float _width = _graphics.GraphicsDevice.Viewport.Width;
            float _height = _graphics.GraphicsDevice.Viewport.Height;

            int _numSquaresX = (int) (_width - SquareSize) / SquareSize;
            int _numSquaresY = (int) _height / SquareSize;

            Solid = new bool[_numSquaresY, _numSquaresX];

            Random random = new Random();

            for (int i = 0; i < _numSquaresY; i++)
            {
                for (int j = 0; j < _numSquaresX; j++)
                {
                    Solid[i, j] = !(i == 0 && j == 0) && random.Next(0, 5) == 1;
                }
            }
            _player.Initialize(_graphics.GraphicsDevice);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _texture = new Texture2D(_spriteBatch.GraphicsDevice, 1, 1);
            _texture.SetData(new[] { Color.Black });

            ItemDrawer.Initialize(this);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            _player.Update(this, gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);

            _spriteBatch.Begin();

            for (int i = 0; i < Solid.GetLength(0); i++)
            {
                for (int j = 0; j < Solid.GetLength(1); j++)
                {
                    if (Solid[i, j])
                    {
                        _spriteBatch.Draw(_texture, new Rectangle(j * SquareSize, i * SquareSize, SquareSize, SquareSize), Color.White);
                    }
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

