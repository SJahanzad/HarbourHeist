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

        protected InteractiveBuilding(Vector2 squareCoords, int width, int height) : base(squareCoords, width, height)
        {
        }

        public override void Draw(GameLabGame game, SpriteBatch spriteBatch)
        {
            Vector2 position = SquareCoords * game.SquareSize;

            // Draw the building
            if (Focused)
            {
                // Draw the focused texture
                spriteBatch.Draw(_focusedTexture, position, Color.White);
            }
            else
            {
                // Draw regular texture
                spriteBatch.Draw(_texture, position, Color.White);
            }
        }
    }
}
