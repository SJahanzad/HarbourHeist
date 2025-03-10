using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class Player
    {
        private float _velocity = 400;
        private Texture2D _texture;
        private float _radius = 50;
        private PlayerIndex _playerIndex;

        private GamePadWrapper _gamePad;

        public Vector2 Location { get; set; }

        public Player(PlayerIndex playerIndex)
        {
            Location = new Vector2(50, 50);
            _playerIndex = playerIndex;
        }

        public void Initialize(GraphicsDevice graphics)
        {
            _texture = Utils.CreateCircleTexture(graphics, 50);
            _gamePad = new GamePadWrapper(_playerIndex);
        }

        public void Update(GameTime gameTime, GameLabGame game)
        {
            _gamePad.Update();

            Vector2 delta = _gamePad.MovementDirection;
            
            // Normalize delta
            if (delta.LengthSquared() > 0)
            {
                delta.Normalize();
            }

            
            // Scale delta by velocity
            delta *= _velocity * (float) gameTime.ElapsedGameTime.TotalSeconds;

            Vector2 offsetX = new Vector2(_radius, 0);
            Vector2 offsetY = new Vector2(0, _radius);

            // Calculate where to move to
            delta = ClipDelta(game, Location, delta);

            // Update location
            Location += delta;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(
                _texture, 
                new Vector2(
                    Location.X - _radius, 
                    Location.Y - _radius
                ), 
                Color.White
            );
        }

        private Vector2 ClipDelta(GameLabGame game, Vector2 location, Vector2 delta)
        {
            int _squareSize = game.SquareSize;
            bool[,] _solid = game.Solid;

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

    }
}
