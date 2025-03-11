using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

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
        
        // Texture of the building
        protected Texture2D _texture;

        abstract public void LoadContent(GameLabGame game);
        abstract public void Draw(GameLabGame game, SpriteBatchWrapper spriteBatch);
        abstract public void Update(GameTime gameTime, GameLabGame game);

        public Building(int squareX, int squareY, int width, int height)
        {
            SquareX = squareX;
            SquareY = squareY;

            Width = width;
            Height = height;
        }
        
    }
}
