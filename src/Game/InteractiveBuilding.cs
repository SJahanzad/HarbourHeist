using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace GameLab
{
    /**
     * InteractiveBuilding is a building that can be interacted with by the player.
     * This includes crafting stations and other 
     * item source buildings.
     *
     * @see CraftingBuilding
     * @see ItemSourceBuilding
     */
    abstract public class InteractiveBuilding : Building
    {
        public bool Focused { get; set; }
        protected Texture2D _focusedTexture;

        public override bool Solid => true;

        protected InteractiveBuilding(int squareX, int squareY, int width, int height) : base(squareX, squareY, width, height)
        {
        }

        public override void Draw(GameLabGame game, SpriteBatch spriteBatch)
        {
            Vector2 position = new Vector2(SquareX, SquareY) * game.SquareSize;
            System.Console.WriteLine("Drawing building at " + position);

            // Draw the building
            if (Focused)
            {
                // Draw the focused texture
                spriteBatch.Draw(
                    _focusedTexture, 
                    new Rectangle((int) position.X, (int) position.Y, game.SquareSize * Width, game.SquareSize * Height),
                    Color.White
                );
            }
            else
            {
                // Draw regular texture
                spriteBatch.Draw(
                    _texture, 
                    new Rectangle((int) position.X, (int) position.Y, game.SquareSize * Width, game.SquareSize * Height),
                    Color.White
                );
            }
        }
    }
}
