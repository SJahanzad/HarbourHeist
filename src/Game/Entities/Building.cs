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

        public Vector2 Position => new Vector2(SquareX, SquareY) * Constants.TileSize;

        // Whether the building is solid (does the player collide with it)
        public abstract bool Solid { get; }

        // Width and height of the building in squares
        public int Width { get; }
        public int Height { get; }

        // Copy of the game object
        protected GameLabGame _game;

        abstract public void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch, bool drawFlags = true);
        abstract public void Update(GameTime gameTime);

        // Add the building to the world (for physics)
        public void AddToWorld()
        {
            if (Solid)
            {
                var tileSize = Constants.TileSize;

                // var body = _game.World.CreateRectangle(
                //     Width ,
                //     Height,
                //     1f,
                //     new Physics.Vector2(
                //         SquareX + Width * 0.5f,
                //         SquareY + Height * 0.5f
                //     ),
                //     0f,
                //     BodyType.Static
                // );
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

        public void DrawLabel(SpriteBatchWrapper spriteBatch, string text)
        {
            spriteBatch.DrawText(
                (textSize) => Position + (Vector2.UnitX * Width * 0.5f - Vector2.UnitY) * Constants.TileSize,
                text,
                1f,
                Color.White,
                LayerManager.GetBuildingLabelLayer()
            );
        }
    }
}
