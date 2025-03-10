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
        private bool[,] _solid;
        private static int _squareSize = 200;
        private Vector2 _location;
        private float _velocity = 400;
        private Texture2D _circleTexture;
        private float _radius = 50;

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
            //_graphics.ToggleFullScreen();
            _graphics.ApplyChanges();

            float _width = _graphics.GraphicsDevice.Viewport.Width;
            float _height = _graphics.GraphicsDevice.Viewport.Width;

            int _numSquaresX = (int)_width / _squareSize;
            int _numSquaresY = (int)_height / _squareSize;

            _solid = new bool[_numSquaresY, _numSquaresX];

            Random random = new Random();

            for (int i = 0; i < _numSquaresY; i++)
            {
                for (int j = 0; j < _numSquaresX; j++)
                {
                    _solid[i, j] = !(i == 0 && j == 0) && random.Next(0, 5) == 1;
                }
            }

            _location = new Vector2(_squareSize / 2, _squareSize / 2);

            _circleTexture = createCircleText((int)_radius);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _texture = new Texture2D(_spriteBatch.GraphicsDevice, 1, 1);
            _texture.SetData(new[] { Color.Black });

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // Compute movement direction
            bool moveUp = Keyboard.GetState().IsKeyDown(Keys.Up);
            bool moveDown = Keyboard.GetState().IsKeyDown(Keys.Down);
            bool moveLeft = Keyboard.GetState().IsKeyDown(Keys.Left);
            bool moveRight = Keyboard.GetState().IsKeyDown(Keys.Right);

            Vector2 delta = Vector2.Zero;


            if (moveUp)
            {
                delta.Y = -1;
            }
            if (moveDown)
            {
                delta.Y = 1;
            }
            if (moveLeft)
            {
                delta.X = -1;
            }
            if (moveRight)
            {
                delta.X = 1;
            }

            // Normalize delta
            if (delta.LengthSquared() > 0)
            {
                delta.Normalize();
            }

            // Scale delta by velocity
            delta *= _velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;

            Vector2 offsetX = new Vector2(_radius, 0);
            Vector2 offsetY = new Vector2(0, _radius);

            // Calculate where to move to
            delta = ClipDelta(_location, delta);

            // Update location
            _location += delta;

            base.Update(gameTime);
        }

        private Vector2 ClipDelta(Vector2 location, Vector2 delta)
        {
            int squareX = (int)(location.X / _squareSize);
            int squareY = (int)(location.Y / _squareSize);

            // Check collisions with edges
            if (squareX + 1 >= _solid.GetLength(1) || _solid[squareY, squareX + 1])
            {
                delta.X = Math.Min(delta.X, _squareSize - (location.X % _squareSize) - _radius);
            }
            if (squareX - 1 < 0 || _solid[squareY, squareX - 1])
            {
                delta.X = Math.Max(delta.X, -(location.X % _squareSize) + _radius);
            }

            if (squareY + 1 >= _solid.GetLength(0) || _solid[squareY + 1, squareX])
            {
                delta.Y = Math.Min(delta.Y, _squareSize - (location.Y % _squareSize) - _radius);
            }
            if (squareY - 1 < 0 || _solid[squareY - 1, squareX])
            {
                delta.Y = Math.Max(delta.Y, -(location.Y % _squareSize) + _radius);
            }

            // Check collisions with corners
            for (int deltaX = -1; deltaX <= 1; deltaX += 2)
            {
                for (int deltaY = -1; deltaY <= 1; deltaY += 2)
                {
                    // Check whether neighbour in direction deltaX, deltaY is solid
                    if (
                            squareX + deltaX >= _solid.GetLength(1) ||
                            squareX + deltaX < 0 ||
                            squareY + deltaY >= _solid.GetLength(0) ||
                            squareY + deltaY < 0 ||
                            _solid[squareY + deltaY, squareX + deltaX]
                       )
                    {
                        Vector2 corner = new Vector2(
                            (squareX + Math.Max(0, deltaX)) * _squareSize,
                            (squareY + Math.Max(0, deltaY)) * _squareSize
                        );


                        // Check whether there is a collision with the corner
                        if (Vector2.Distance(location + delta, corner) < _radius)
                        {
                            Vector2 locationToCorner = corner - location;
                            locationToCorner.Normalize();

                            // Tangent to circle around corner with which we are colliding
                            Vector2 tangent = new Vector2(-locationToCorner.Y, locationToCorner.X);
                            tangent.Normalize();

                            float distanceToCollision = Vector2.Distance(location, corner) - _radius;

                            delta = locationToCorner * distanceToCollision + tangent * Vector2.Dot(delta, tangent);
                        }
                    }
                }


            }

            return delta;
        }


        private Texture2D createCircleText(int radius)
        {
            Texture2D texture = new Texture2D(GraphicsDevice, radius * 2, radius * 2);

            Color[] data = new Color[(radius * 2) * (radius * 2)];

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = Color.Transparent;
            }

            for (int i = 0; i < radius * 2; i++)
            {
                for (int j = 0; j < radius * 2; j++)
                {
                    if (Math.Sqrt(Math.Pow(i - radius, 2) + Math.Pow(j - radius, 2)) < radius)
                    {
                        data[i * radius * 2 + j] = Color.Red;
                    }
                }
            }

            texture.SetData(data);

            return texture;
        }


        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);

            _spriteBatch.Begin();

            for (int i = 0; i < _solid.GetLength(0); i++)
            {
                for (int j = 0; j < _solid.GetLength(1); j++)
                {
                    if (_solid[i, j])
                    {
                        _spriteBatch.Draw(_texture, new Rectangle(j * _squareSize, i * _squareSize, _squareSize, _squareSize), Color.White);
                    }
                }
            }

            // Draw circle at location (location is center)
            _spriteBatch.Draw(_circleTexture, new Vector2(_location.X - _radius, _location.Y - _radius), Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}

