using System;
using System.Linq.Expressions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using Myra.Graphics2D;

namespace GameLab
{
    public class SpriteBatchWrapper
    {
        private GameLabGame _game;
        public SpriteBatch _spriteBatch;
        public GraphicsDevice GraphicsDevice { get; }
        public bool Isometric { get; }
        private OrthographicCamera _camera;

        public SpriteBatchWrapper(GameLabGame game, GraphicsDevice graphicsDevice, OrthographicCamera camera, bool isometric = false)
        {
            _game = game;
            _spriteBatch = new SpriteBatch(graphicsDevice);
            _camera = camera;
            GraphicsDevice = graphicsDevice;
            Isometric = isometric;
        }

        public void Draw(Texture2D texture, Vector2 position, Color color, float scale = 1.0f, float layer = 0.5f)
        {
            _spriteBatch.Draw(
                texture,
                position,
                null,
                color,
                0,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                layer
            );
        }

        public void DrawAnimated(AnimatedSprite sprite, Vector2 position, Vector2 size, Color color, float layer = 0.5f)
        {
            Texture2D texture = sprite.TextureRegion.Texture;
            Rectangle bounds = sprite.TextureRegion.Bounds;
            _spriteBatch.Draw(texture, position, bounds, sprite.Color * sprite.Alpha, 0, sprite.Origin, 1, sprite.Effect, layer);
        }

        public void Draw(Texture2D texture, Rectangle destinationRectangle, Color color, float layer = 0.5f)
        {
            _spriteBatch.Draw(texture, destinationRectangle, null, color, 0, Vector2.Zero, SpriteEffects.None, layer);
        }

        public void DrawCenter(Texture2D texture, Vector2 position, Color color, float scale = 1.0f, float layer = 0.5f)
        {
            _spriteBatch.Draw(
                texture,
                position,
                null,
                color,
                0,
                new Vector2(texture.Width / 2, texture.Height / 2),
                scale,
                SpriteEffects.None,
                layer
            );
        }

        public void DrawPartial(Texture2D texture, Rectangle destRect, Color color, float percent, float layer = 0.5f)
        {
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            int sourceYRemain = (int) (percent*texture.Height);
            int destYStartOffset = destRect.Y;//(int) ((1-percent)*itemIconSize);
            destRect.Height = (int) (percent*itemIconSize);
            
            Rectangle sourceRect = new Rectangle(0, 0, texture.Width, sourceYRemain);
            _spriteBatch.Draw(
                texture,
                destRect,
                sourceRect,
                color,
                0,
                Vector2.Zero,
                SpriteEffects.None,
                layer
            );
        }

        public void DrawPartialOverlaid(Texture2D texture, Rectangle destRect, Color color, float percent, float layer = 0.5f)
        {
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            int height = (int) ((1-percent)*itemIconSize);
            
            Rectangle overlay = new Rectangle(destRect.X+2, destRect.Y+2, itemIconSize-4, height-4);

            Draw(texture, destRect, Color.White, layer);
            Draw(Art.Overlay, overlay, Color.White, layer);
        }

        public void DrawString(SpriteFont font, string text, Vector2 position, Color color, float scale = 1f, float layer = 0.5f)
        {
            _spriteBatch.DrawString(font, text, position, color, 0, Vector2.Zero, scale, SpriteEffects.None, layer);
        }

        /*
         * Draw a piece of text with correct font and background for legibility.
         * @param centerLocation: The location of the text as a function of the size of the text
         * when drawn.
         * @param text: The text to draw.
         * @param scale: The scale of the text.
         * @param textColour: The colour of the text.
         */
        public void DrawText(
            Func<Vector2, Vector2> centerLocation,
            string text,
            float scale,
            Color textColour
        )
        {
            Vector2 textSize = Art.Font.MeasureString(text) * scale;
            Vector2 backgroundSize = textSize * 1.2f;

            Vector2 topLeftCorner = centerLocation(textSize) - textSize * 0.5f;

            // Draw background behind name
            this.Draw(
                Art.Pixel,
                new Rectangle(
                    (int)(topLeftCorner.X - (backgroundSize.X - textSize.X) / 2),
                    (int)(topLeftCorner.Y - (backgroundSize.Y - textSize.Y) / 2),
                    (int)backgroundSize.X,
                    (int)backgroundSize.Y
                ),
                new Color(0, 0, 0, 180)
            );

            // Draw name
            this.DrawString(Art.Font, text, topLeftCorner, textColour, scale);
        }

        public Vector2 ToIsometric(Vector2 position)
        {
            return position;
        }
        

        public void Begin()
        {
            if (Isometric)
            {
                float skewFactor = 0.5f;
                float scale = 0.5f;
                Matrix isometricMatrix = (
                    Matrix.CreateRotationZ(MathHelper.ToRadians(45)) *
                    Matrix.CreateScale(scale, skewFactor * scale, 1)
                    + Matrix.CreateTranslation(new Vector3(GraphicsDevice.Viewport.Width / 3, 0, 0))
                );

                _spriteBatch.Begin(
                    transformMatrix: isometricMatrix,
                    sortMode: SpriteSortMode.BackToFront,
                    blendState: BlendState.AlphaBlend,
                    samplerState: SamplerState.PointClamp
                );
            }
            else
            {
                _spriteBatch.Begin(
                    sortMode: SpriteSortMode.Immediate,
                    samplerState: SamplerState.PointClamp,
                    blendState: BlendState.AlphaBlend,
                    transformMatrix: _camera.GetViewMatrix()
                );
            }
        }

        public void End()
        {
            _spriteBatch.End();
        }
    }
}
