using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;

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

        protected void Draw(SpriteBatchWrapper spriteBatch, Texture2D texture)
        {
            Vector2 position = new Vector2(SquareX, SquareY) * Constants.TileSize;

            // Highlight the building when focused
            // Keep the original color when not focused
            Color normalTint = Color.White;
            Color focusedTint = new Color(255, 255, 255, 128);

            var layer = LayerManager.GetEntityLayer(position + Vector2.UnitY * Constants.TileSize * Height);

            // Draw the building
            spriteBatch.Draw(
                texture,
                new Rectangle(
                    (int) position.X,
                    (int) position.Y,
                    Constants.TileSize * Width,
                    Constants.TileSize * Height
                ),
                normalTint,
                layer: layer
            );
            spriteBatch.Draw(
                texture,
                new Rectangle(
                    (int) position.X,
                    (int) position.Y,
                    Constants.TileSize * Width,
                    Constants.TileSize * Height
                ),
                Focused ? focusedTint : normalTint,
                layer: layer + 0.001f
            );

            Focused = false;
        }

        protected void DrawAnimated(SpriteBatchWrapper spriteBatch, AnimatedSprite texture)
        {
            Vector2 position = new Vector2(SquareX, SquareY) * Constants.TileSize;

            // Highlight the building when focused
            // Keep the original color when not focused
            Color normalTint = Color.White;
            Color focusedTint = new Color(255, 255, 255, 128);

            // Draw the building
            spriteBatch.DrawAnimated(
                texture,
                new Vector2(
                    position.X,
                    position.Y - Constants.TileSize * (Height - 1) //Fix for weird y-offset. Why is this needed?
                ),
                new Vector2(
                    Constants.TileSize * Width,
                    Constants.TileSize * Height
                ),
                normalTint
            );
            spriteBatch.DrawAnimated(
                texture,
                new Vector2(
                    position.X,
                    position.Y - Constants.TileSize * (Height - 1) //Fix for weird y-offset. Why is this needed?
                    
                ),
                new Vector2(
                    Constants.TileSize * Width,
                    Constants.TileSize * Height
                ),
                Focused ? focusedTint : normalTint
            );

            Focused = false;
        }
    }
}
