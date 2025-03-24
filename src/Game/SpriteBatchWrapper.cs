using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace GameLab
{
    public class SpriteBatchWrapper
    {
        private GameLabGame _game;
        private SpriteBatch _spriteBatch;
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

        public void Draw(Texture2D texture, Vector2 position, Color color, float spriteScale = 1f)
        {
            _spriteBatch.Draw(
                texture,
                position,
                null, //Source rectangle
                color,
                0f, //Rotation
                Vector2.Zero, //Center of rotation
                spriteScale,
                SpriteEffects.None,
                0f); //A depth of the layer
        }

        public void Draw(Texture2D texture, Rectangle destinationRectangle, Rectangle sourceRectangle, Color color)
        {
            _spriteBatch.Draw(texture, destinationRectangle, sourceRectangle, color);
        }

        public void Draw(Texture2D texture, Rectangle destinationRectangle, Color color)
        {
            _spriteBatch.Draw(texture, destinationRectangle, color);
        }

        public void DrawString(SpriteFont font, string text, Vector2 position, Color color)
        {
            _spriteBatch.DrawString(font, text, position, color);
        }

        public void DrawString(SpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth)
        {
            _spriteBatch.DrawString(font, text, position, color, rotation, origin, scale, effects, layerDepth);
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
