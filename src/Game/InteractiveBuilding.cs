using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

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
        public override bool Solid => true;

        protected InteractiveBuilding(
            GameLabGame game,
            int squareX, 
            int squareY, 
            int width, 
            int height
        ) : base(game, squareX, squareY, width, height)
        {
        }

        protected void Draw(
            GameLabGame game, 
            SpriteBatchWrapper spriteBatch,
            Texture2D texture
        )
        {
            Vector2 position = new Vector2(SquareX, SquareY) * game.SquareSize;

            // Draw the building
            spriteBatch.Draw(
                texture,
                new Rectangle(
                    (int) position.X,
                    (int) position.Y,
                    game.SquareSize * Width,
                    game.SquareSize * Height
                ),
                Focused ? Color.White : Color.White * 0.5f
            );

            Focused = false;
        }
    }
}
