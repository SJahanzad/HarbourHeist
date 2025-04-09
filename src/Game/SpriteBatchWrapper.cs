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

        public void Draw(Texture2D texture, Vector2 position, Color color, float scale = 1.0f)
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
                0
            );
        }

        public void Draw(
            Texture2D texture,
            Vector2 position,
            Color color,
            float rotation,
            Vector2 origin,
            float scale
        )
        {
            _spriteBatch.Draw(
                texture,
                position,
                null,
                color,
                rotation,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0
            );
        }

        public void DrawAnimated(AnimatedSprite sprite, Vector2 position, Vector2 size, Color color)
        {
            Texture2D texture = sprite.TextureRegion.Texture;
            Rectangle bounds = sprite.TextureRegion.Bounds;
            _spriteBatch.Draw(texture, position, bounds, sprite.Color * sprite.Alpha, 0, sprite.Origin, 1, sprite.Effect, sprite.Depth);
        }

        public void Draw(Texture2D texture, Rectangle destinationRectangle, Color color)
        {
            _spriteBatch.Draw(texture, destinationRectangle, color);
        }

        public void DrawCenter(Texture2D texture, Vector2 position, Color color, float scale = 1.0f)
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
                0
            );
        }

        public void DrawPartial(Texture2D texture, Rectangle destRect, Color color, float percent)
        {
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            int sourceYStart = (int) ((1-percent)*texture.Height);
            int sourceYRemain = texture.Height - sourceYStart;
            int destYStartOffset = (int) ((1-percent)*itemIconSize);
            int destYRemain = itemIconSize - destYStartOffset;
            destRect.Height = destYRemain;
            destRect.Y = destRect.Y + destYStartOffset;
            Rectangle sourceRect = new Rectangle(0, sourceYStart, texture.Width, sourceYRemain);
            _spriteBatch.Draw(
                texture,
                destRect,
                sourceRect,
                color,
                0,
                Vector2.Zero,
                SpriteEffects.None,
                0
            );
        }

        public void DrawString(SpriteFont font, string text, Vector2 position, Color color, float scale = 1f)
        {
            _spriteBatch.DrawString(font, text, position, color, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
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
