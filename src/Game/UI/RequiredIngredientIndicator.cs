using System;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class RequiredIngredientIndicator
    {
        public Item Item { get; }

        private static float Scale
        {
            get
            {
                return ConfigurationManager.GetConfig().UI.RequiredIngredientIndicator.TextureScale;
            }
        } 

        public static float Width
        {
            get
            {
                return Art.RequiredIngredientIndicator.Width * Scale;
            }

        }

        public static float Height
        {
            get
            {
                return Art.RequiredIngredientIndicator.Height * Scale;
            }

        }

        public RequiredIngredientIndicator(Item item)
        {
            Item = item;
        }

        public void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch, Vector2 position)
        {
            var config = ConfigurationManager.GetConfig().UI.RequiredIngredientIndicator;
            
            // Calculate height offset
            var animationOffset = new Vector2(
                0,
                (float) Math.Sin(gameTime.TotalGameTime.TotalSeconds * config.AnimationSpeed) * config.AnimationScale
            );

            // Draw the required item indicator
            var texture = Art.RequiredIngredientIndicator;
            spriteBatch.Draw(
                texture, 
                position + animationOffset,
                Color.White, 
                Scale
            );

            // Calculate scale to fit into the indicator
            var itemTexture = Utils.GetItemTexture(Item);
            var itemScale = Math.Min(
                (float) (Width * 0.85) / itemTexture.Width,
                (float) (Width * 0.85) / itemTexture.Height
            );

            // Draw item texture
            spriteBatch.DrawCenter(
                itemTexture,
                position + new Vector2(Width / 2, Width / 2) + animationOffset,
                Color.White,
                itemScale
            );
        }
    }
}
