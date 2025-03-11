using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    abstract public class Building
    {
        // Coordinates of the building in squares
        public Vector2 SquareCoords { get; }

        // Whether the building is solid (does the player collide with it)
        public abstract bool Solid { get; }

        // Width and height of the building in squares
        public int Width { get; }
        public int Height { get; }
        
        // Texture of the building
        protected Texture2D _texture;

        abstract public void LoadContent(GameLabGame game);
        abstract public void Draw(GameLabGame game, SpriteBatch spriteBatch);
        abstract public void Update(GameTime gameTime, GameLabGame game);

        public Building(Vector2 squareCoords, int width, int height)
        {
            SquareCoords = squareCoords;
            Width = width;
            Height = height;
        }
        
    }
}
