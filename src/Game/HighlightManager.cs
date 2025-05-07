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

        public bool IsActive { get; private set; } = false;

        private const float _highlightDuration = 1.5f;

        private float _timer = 0f;

        private int _currentIndex = 0;

        public HighlightManager(GameLabGame game)
        {
            _game = game;

            _highlightTexture = new Texture2D(game.GraphicsDevice, 1, 1);
            _highlightTexture.SetData(new[] { Color.White });
        }

        public void Start()
        {
            if (_rectangles.Count == 0) {
                IsActive = false;
                return;
            }
            IsActive = true;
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

        public void DrawHighlight(Rectangle rectangle)
        {
            _game.SpriteBatchWrapper.Draw(
                _highlightTexture, 
                rectangle, 
                Color.Purple * 0.5f,
                layer: LayerManager.GetItemHighlightLayer()
            );
        }
        
        public void Update(GameTime gameTime)
        {
            if (!IsActive) return;

            _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_timer >= _highlightDuration)
            {
                _timer = 0;
                _currentIndex++;
                if (_currentIndex >= _rectangles.Count)
                {
                    IsActive = false;
                }
            }
        }

        public void DrawOverlay(GameTime gameTime)
        {
            if (!IsActive) return;
            var rectangles = _rectangles[_currentIndex];
            foreach (var rectangle in rectangles) {
                DrawHighlight(rectangle);
            }
        }
    }
}