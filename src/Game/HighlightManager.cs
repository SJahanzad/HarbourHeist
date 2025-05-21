using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
namespace GameLab
{
    public class HighlightManager
    {
        private GameLabGame _game;

        private readonly List<List<Rectangle>> _rectangles = new List<List<Rectangle>>();

        private Texture2D _highlightTexture;
        private Texture2D _overlayTexture;
        private Color _overlayColor;

        public bool IsActive { get; private set; } = false;

        public HighlightState HighlightState { get; private set; } = HighlightState.None;

        private float _highlightDuration;
        private bool _highlightEnabled;
        private float _countdownDuration;
        private int _countdownFrom = 0;

        private float _timer = 0f;

        private int _currentIndex = 0;

        private int _pixelWidth = 0;
        private int _pixelHeight = 0;

        public HighlightManager(
            GameLabGame game,
            Color overlayColor,
            bool fadeIn = false,
            int pixelWidth = 0,
            int pixelHeight = 0
        )
        {
            _game = game;
            _overlayColor = overlayColor;

            // create a texture with a circular gradient from white to black
            _highlightTexture = new Texture2D(game.GraphicsDevice, Constants.TileSize, Constants.TileSize);
            Color[] data = new Color[Constants.TileSize * Constants.TileSize];
            for (int i = 0; i < Constants.TileSize; i++) {
                for (int j = 0; j < Constants.TileSize; j++) {
                    int a = i - Constants.TileSize / 2;
                    int b = j - Constants.TileSize / 2;
                    float distance = (float)Math.Sqrt(a * a + b * b);
                    if (fadeIn) {
                        float normalizedDistance = 2 * distance / Constants.TileSize;
                        data[i * Constants.TileSize + j] = Color.Lerp(Color.Transparent, Color.White, normalizedDistance);
                    }
                    else {
                        data[i * Constants.TileSize + j] = distance < Constants.TileSize / 2 ? Color.Transparent : Color.White;
                    }
                }
            }
            _highlightTexture.SetData(data);

            _overlayTexture = new Texture2D(_game.GraphicsDevice, 1, 1);
            _overlayTexture.SetData(new Color[] { Color.White });

            _highlightDuration = ConfigurationManager.GetConfig().UI.WorkshopSpotlight.Duration;
            _highlightEnabled = ConfigurationManager.GetConfig().UI.WorkshopSpotlight.Enabled;
            _countdownDuration = ConfigurationManager.GetConfig().UI.WorkshopSpotlight.CountdownDuration;

            _pixelWidth = pixelWidth;
            _pixelHeight = pixelHeight;
        }

        public void SetOverlayColor(Color color)
        {
            _overlayColor = color;
        }

        public void Start()
        {
            if (_game.GameState != GameState.InGame || HighlightState != HighlightState.None) return;

            if (!_highlightEnabled || _rectangles.Count == 0) {
                HighlightState = HighlightState.Countdown;
            }
            else {
                HighlightState = HighlightState.Spotlights;
            }
            _timer = 0f;
            _currentIndex = 0;
        }

        public void AddRectangle(Rectangle rectangle)
        {
            _rectangles.Add(new List<Rectangle> { rectangle });
        }

        public void AddRectangle(Rectangle rectangle, int ordering)
        {
            if (ordering < 0) {
                ordering = 0;
            }
            else if (ordering >= _rectangles.Count) {
                _rectangles.Add(new List<Rectangle> {});
                ordering = _rectangles.Count - 1;
            }
            _rectangles[ordering].Add(rectangle);
        }

        public void AddRectangles(List<Rectangle> rectangles)
        {
            _rectangles.Add(rectangles);
        }

        private void DrawText(string text, float scale = 1f, int row = 0) {
            Vector2 drawPosition = new Vector2(
                _pixelWidth / 2,
                _pixelHeight / 2
            );

            // Center the text
            drawPosition.X -= Art.Font.MeasureString(text).X * scale / 2;
            drawPosition.Y -= Art.Font.MeasureString(text).Y * scale / 2;

            // Center the text vertically
            drawPosition.Y += Art.Font.MeasureString(text).Y * scale * row;

            _game.SpriteBatchWrapper.Begin(
                sortMode: SpriteSortMode.Immediate,
                rasterizerState: RasterizerState.CullNone
            );
            _game.SpriteBatchWrapper.DrawString(
                Art.Font,
                text,
                drawPosition,
                Color.White,
                scale: scale
            );
            _game.SpriteBatchWrapper.End();
        }

        public void DrawHighlight(Rectangle rectangle)
        {
            _game.SpriteBatchWrapper.Draw(
                _highlightTexture, 
                rectangle, 
                _overlayColor
            );
        }

        private void DrawCountdown()
        {
            string getReadyString = (_countdownFrom - _currentIndex).ToString();
            if (getReadyString == "0") {
                getReadyString = "GO!";
                SoundManager.PlayGoSound("GameBegin");
            }

            DrawText(getReadyString, _pixelHeight / 90);
        }
        
        public void Update(GameTime gameTime)
        {
            if (HighlightState == HighlightState.None) return;

            if (AllPlayerInput.SkipIntroPressed()) {
                HighlightState = HighlightState.None;
                _currentIndex = 0;
                _timer = 0;
                return;
            }

            _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (HighlightState == HighlightState.Spotlights && _timer >= _highlightDuration)
            {
                _timer = 0;
                _currentIndex++;
                if (_currentIndex >= _rectangles.Count)
                {
                    HighlightState = HighlightState.Countdown;
                    _currentIndex = 0;
                    return;
                }
            }
            else if (HighlightState == HighlightState.Countdown)
            {
                bool shouldGoToNextIndex = _currentIndex < _countdownFrom && _timer >= _countdownDuration;
                shouldGoToNextIndex = shouldGoToNextIndex || (_currentIndex == _countdownFrom && _timer >= _countdownDuration / 5);
                if (shouldGoToNextIndex)
                {
                    _timer = 0;
                    _currentIndex++;
                }
                else if (_currentIndex > _countdownFrom)
                {
                    HighlightState = HighlightState.None;
                    _currentIndex = 0;
                    return;
                }
            }
        }

        public void Draw(GameTime gameTime)
        {
            if (HighlightState == HighlightState.None) return;

            _game.GraphicsDevice.SetRenderTarget(_game.SpriteBatchWrapper.SceneRenderTarget);

            _game.GraphicsDevice.Clear(
                ClearOptions.Stencil,
                Color.Black,
                0,
                0
            );
            
            if (HighlightState == HighlightState.Spotlights)
            {
                DrawSpotlights(gameTime);
                DrawOverlay(gameTime);
                var string1 = "Check your targets!";
                var string2 = "Craft and deliver them to your ship to win!";

                DrawText(string1, _pixelHeight / 200, -1);
                DrawText(string2, _pixelHeight / 200, 1);
            }
            else if (HighlightState == HighlightState.Countdown)
            {
                DrawOverlay(gameTime);
                DrawCountdown();
            }

            _game.GraphicsDevice.DepthStencilState = DepthStencilState.None;
        }

        private void DrawSpotlights(GameTime gameTime)
        {
            var stencilWrite = new DepthStencilState() {
                StencilEnable = true,
                StencilFunction = CompareFunction.Always,
                StencilPass = StencilOperation.Replace,
                ReferenceStencil = 1,
                DepthBufferEnable = false
            };

            _game.SpriteBatchWrapper.Begin(
                sortMode: SpriteSortMode.Immediate,
                depthStencilState: stencilWrite,
                rasterizerState: RasterizerState.CullNone
            );

            var rectangles = _rectangles[_currentIndex];
            foreach (var rectangle in rectangles) {
                DrawHighlight(rectangle);
            }

            _game.SpriteBatchWrapper.End();
        }

        public void DrawOverlay(GameTime gameTime)
        {
            var stencilCompare = new DepthStencilState() {
                StencilEnable = true,
                StencilFunction = CompareFunction.NotEqual,
                StencilPass = StencilOperation.Keep,
                ReferenceStencil = 1,
                DepthBufferEnable = false
            };

            _game.SpriteBatchWrapper.Begin(
                sortMode: SpriteSortMode.Immediate,
                blendState: BlendState.AlphaBlend,
                depthStencilState: stencilCompare,
                rasterizerState: RasterizerState.CullNone,
                useViewMatrix: false
            );
            _game.SpriteBatchWrapper.Draw(
                _overlayTexture, 
                new Rectangle(0, 0, _game.Window.ClientBounds.Width, _game.Window.ClientBounds.Height), 
                _overlayColor,
                layer: 1f
            );
            _game.SpriteBatchWrapper.End();
        }

        public void Reset()
        {
            HighlightState = HighlightState.None;
            _rectangles.Clear();
        }
    }

    public enum HighlightState
    {
        None,
        Countdown,
        Spotlights
    }
}
