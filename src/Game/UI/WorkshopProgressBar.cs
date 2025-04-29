using Microsoft.Xna.Framework;

namespace GameLab
{
    public class WorkshopProgressBar
    {
        public Vector2 Position { get; set; }
        public Color Color { get; set; }
        
        private float _width;

        private float Height 
        {
            get {
                return ConfigurationManager.GetConfig().UI.WorkshopProgressBar.Height;
            }
        }

        private float _borderWidth = 1;

        public WorkshopProgressBar(Vector2 position, float width, Color color)
        {
            Position = position;
            this._width = width;
            Color = color;
        }

        public void Draw(SpriteBatchWrapper spriteBatch, float percentage)
        {
            var layer = LayerManager.GetWorkshopProgressBarLayer();

            // Draw border
            spriteBatch.Draw(
                Art.Pixel,
                new Rectangle(
                    (int) Position.X,
                    (int) Position.Y,
                    (int) _width,
                    (int) Height
                ),
                Color.Black,
                layer: layer
            );

            // Draw progress
            var progressWidth = (_width - 2 * _borderWidth) * percentage;

            spriteBatch.Draw(
                Art.Pixel,
                new Rectangle(
                    (int) Position.X + (int) _borderWidth,
                    (int) Position.Y + (int) _borderWidth,
                    (int) progressWidth,
                    (int) Height - 2 * (int) _borderWidth
                ),
                Color,
                layer: layer + 0.001f
            );
        }
    }
}
