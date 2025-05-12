using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class SpriteBatchWrapper
    {
        private GameLabGame _game;
        public SpriteBatch _spriteBatch;
        public GraphicsDevice GraphicsDevice { get; }
        private OrthographicCamera _camera;
        
        // Render targets
        public RenderTarget2D SceneRenderTarget { get; private set; }
        public RenderTarget2D VerticalBlurRenderTarget { get; private set; }
        public RenderTarget2D HorizontalBlurRenderTarget { get; private set; }
        public RenderTarget2D CRTTarget { get; private set; }
        // Blur flag
        private bool _blurred;

        public SpriteBatchWrapper(GameLabGame game, GraphicsDevice graphicsDevice, OrthographicCamera camera, bool isometric = false)
        {
            _game = game;
            _spriteBatch = new SpriteBatch(graphicsDevice);
            _camera = camera;
            GraphicsDevice = graphicsDevice;
        }

        public void LoadContent()
        {
            // Render targets
            int width = GraphicsDevice.PresentationParameters.BackBufferWidth;
            int height = GraphicsDevice.PresentationParameters.BackBufferHeight;
            System.Console.WriteLine($"Width: {width}, Height: {height}");

            SceneRenderTarget = new RenderTarget2D(
                GraphicsDevice, width, height,
                false,
                SurfaceFormat.Color,
                DepthFormat.Depth24Stencil8
            );
            VerticalBlurRenderTarget = new RenderTarget2D(
                GraphicsDevice, width, height
            );
            HorizontalBlurRenderTarget = new RenderTarget2D(
                GraphicsDevice, width, height
            );
            CRTTarget = new RenderTarget2D(
                GraphicsDevice, width, height
            );
        }

        public void Draw(
            Texture2D texture,
            Vector2 position,
            Color color,
            float rotation = 0f, 
            Vector2 origin = default(Vector2),
            float scale = 1.0f,
            float layer = 0.5f
        )
        {
            _spriteBatch.Draw(
                texture,
                position,
                null,
                color,
                rotation,
                origin,
                scale,
                SpriteEffects.None,
                layer
            );
        }

        public void DrawCircle(
            Vector2 middlePoint,
            int radius,
            Color color
        )
        {
            var texture = Utils.CreateCircleTexture(
                GraphicsDevice,
                radius,
                color
            );
            _spriteBatch.Draw(
                texture,
                middlePoint - new Vector2(radius, radius),
                null,
                color,
                0,
                Vector2.Zero,
                1,
                SpriteEffects.None,
                0.5f
            );
        }


        public void DrawAnimated(AnimatedSprite sprite, Vector2 position, float layer = 0.5f)
        {
            Texture2D texture = sprite.TextureRegion.Texture;
            Rectangle bounds = sprite.TextureRegion.Bounds;
            _spriteBatch.Draw(texture, position, bounds, sprite.Color * sprite.Alpha, 0, sprite.Origin, 1, sprite.Effect, layer);
        }

        public void Draw(Texture2D texture, Rectangle destinationRectangle, Color color, float layer = 0.5f)
        {
            _spriteBatch.Draw(texture, destinationRectangle, null, color, 0, Vector2.Zero, SpriteEffects.None, layer);
        }

        public void Draw(Texture2D texture, Vector2 position, Rectangle sourceRectangle, Color color, float layer = 0.5f)
        {
            _spriteBatch.Draw(
                texture,
                position,
                sourceRectangle,
                color,
                0,
                Vector2.Zero,
                1.0f,
                SpriteEffects.None,
                layer
            );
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
            int height = (int) (percent * itemIconSize);
            
            Rectangle overlay = new Rectangle(
                destRect.X,
                destRect.Y + destRect.Height - height,
                itemIconSize,
                height
            );

            Draw(texture, destRect, Color.White, layer + 0.001f);
            if (percent < 1)
            {
                Draw(Art.Pixel, overlay, Art.ProgressBarColor, layer);
            }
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
            Color textColour,
            float layer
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
                new Color(0, 0, 0, 180),
                layer: layer
            );

            // Draw name
            this.DrawString(Art.Font, text, topLeftCorner, textColour, scale, layer: layer + 0.001f);
        }

        public Vector2 ToIsometric(Vector2 position)
        {
            return position;
        }
        
        public void BeginDrawing(bool blurred = false)
        {
            _blurred = blurred;

            GraphicsDevice.SetRenderTarget(SceneRenderTarget);
            GraphicsDevice.Clear(Color.Transparent);
            GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;
        }

        public void Begin(
            Effect effect = null,
            SpriteSortMode sortMode = SpriteSortMode.FrontToBack,
            BlendState blendState = null,
            DepthStencilState depthStencilState = null,
            RasterizerState rasterizerState = null,
            bool useViewMatrix = true
        )
        {
            if (blendState == null) {
                blendState = BlendState.AlphaBlend;
            }
            _spriteBatch.Begin(
                sortMode: sortMode,
                samplerState: SamplerState.PointClamp,
                blendState: blendState,
                transformMatrix: useViewMatrix ? _camera.GetViewMatrix() : null,
                effect: effect,
                depthStencilState: depthStencilState,
                rasterizerState: rasterizerState
            );
        }

        
        public void End()
        {
            _spriteBatch.End();
        }

        public void Apply()
        {
            DrawCRT();

            GraphicsDevice.SetRenderTarget(null);
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();
            _spriteBatch.Draw(CRTTarget, Vector2.Zero, Color.White);
            _spriteBatch.End();
        }

        public void EndDrawing()
        {
            if (_blurred)
            {
                // Apply horizontal blur
                GraphicsDevice.SetRenderTarget(HorizontalBlurRenderTarget);
                GraphicsDevice.Clear(Color.Transparent);

                Art.BlurEffect.Parameters["TextureSize"].SetValue(
                    new Vector2(
                        SceneRenderTarget.Width,
                        SceneRenderTarget.Height
                    )
                );
                Art.BlurEffect.CurrentTechnique = Art.BlurEffect.Techniques["BlurHorizontal"];

                _spriteBatch.Begin(
                    SpriteSortMode.Immediate,
                    BlendState.Opaque,
                    null, 
                    null, 
                    null,
                    Art.BlurEffect
                );
                _spriteBatch.Draw(SceneRenderTarget, Vector2.Zero, Color.White);
                _spriteBatch.End();

                // Apply vertical blur
                GraphicsDevice.SetRenderTarget(VerticalBlurRenderTarget);
                GraphicsDevice.Clear(Color.Transparent);

                Art.BlurEffect.Parameters["TextureSize"].SetValue(
                    new Vector2(
                        HorizontalBlurRenderTarget.Width,
                        HorizontalBlurRenderTarget.Height
                    )
                );
                Art.BlurEffect.CurrentTechnique = Art.BlurEffect.Techniques["BlurVertical"];

                _spriteBatch.Begin(
                    SpriteSortMode.Immediate,
                    BlendState.Opaque,
                    null, 
                    null, 
                    null,
                    Art.BlurEffect
                );

                _spriteBatch.Draw(HorizontalBlurRenderTarget, Vector2.Zero, Color.White);
                _spriteBatch.End();

                // Draw the blurred scene to the back buffer
                GraphicsDevice.SetRenderTarget(SceneRenderTarget);
                GraphicsDevice.Clear(Color.Black);
                _spriteBatch.Begin();
                _spriteBatch.Draw(VerticalBlurRenderTarget, Vector2.Zero, Color.White);
                _spriteBatch.End();
            }
            else
            {
                GraphicsDevice.SetRenderTarget(SceneRenderTarget);
            }

            _blurred = false;
        }

        private void DrawCRT()
        {
            GraphicsDevice.SetRenderTarget(CRTTarget);
            GraphicsDevice.Clear(Color.Black);
            _game.CRTEffect.CurrentTechnique = _game.CRTEffect.Techniques["CRT"];
            _spriteBatch.Begin(
                SpriteSortMode.Immediate, 
                BlendState.Opaque, 
                samplerState: null, 
                depthStencilState: null, 
                rasterizerState: null,
                effect: _game.CRTEffect
            );
            _spriteBatch.Draw(SceneRenderTarget, Vector2.Zero, Color.White);
            _spriteBatch.End();
        }
    }
}
