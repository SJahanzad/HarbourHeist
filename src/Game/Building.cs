using Microsoft.Xna.Framework;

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
