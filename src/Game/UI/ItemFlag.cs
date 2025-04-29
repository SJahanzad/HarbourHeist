using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ItemFlag
    {
        public Item Item { get; }
        public Texture2D Texture { get; set; }
        private static float Scale
        {
            get
            {
                return ConfigurationManager.GetConfig().UI.ItemFlag.TextureScale;
            }
        } 

        public static float Width
        {
            get
            {
                return Art.PickUpFlag.Width * Scale;
            }

        }

        public static float Height
        {
            get
            {
                return Art.PickUpFlag.Height * Scale;
            }

        }

        public ItemFlag(Item item, Texture2D texture)
        {
            Item = item;
            Texture = texture;
        }

        public void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch, Vector2 position)
        {
            var config = ConfigurationManager.GetConfig().UI.ItemFlag;
            
            // Calculate height offset
            var animationOffset = new Vector2(
                0,
                (float) Math.Sin(gameTime.TotalGameTime.TotalSeconds * config.AnimationSpeed) * config.AnimationScale
            );

            // Draw the required item indicator
            var texture = Texture;
            spriteBatch.Draw(
                texture, 
                position + animationOffset,
                Color.White, 
                scale: Scale,
                layer: LayerManager.GetItemFlagBackgroundLayer()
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
                position + new Vector2(Width / 2, Height / 2) + animationOffset,
                Color.White,
                itemScale,
                layer: LayerManager.GetItemFlagLayer()
            );
        }
    }
}
