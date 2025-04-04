using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Dynamics;
using Physics = nkast.Aether.Physics2D.Common;

namespace GameLab
{
    abstract public class Building
    {
        // Coordinates of the building in squares
        public int SquareX { get; }
        public int SquareY { get; }

        // Whether the building is solid (does the player collide with it)
        public abstract bool Solid { get; }

        // Width and height of the building in squares
        public int Width { get; }
        public int Height { get; }

        // Copy of the game object
        protected GameLabGame _game;

        abstract public void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch);
        abstract public void Update(GameTime gameTime);

        // Add the building to the world (for physics)
        public void AddToWorld()
        {
            if (Solid)
            {
                var tileSize = Constants.TileSize;

                var body = _game.World.CreateRectangle(
                    Width * tileSize,
                    Height * tileSize,
                    1f,
                    new Physics.Vector2(
                        SquareX * tileSize + Width * tileSize / 2,
                        SquareY * tileSize + Height * tileSize / 2
                    ),
                    0f,
                    BodyType.Static
                );
            }
        }

        public Building(GameLabGame game, int squareX, int squareY, int width, int height)
        {
            _game = game;

            SquareX = squareX;
            SquareY = squareY;

            Width = width;
            Height = height;
        }
    }
}
