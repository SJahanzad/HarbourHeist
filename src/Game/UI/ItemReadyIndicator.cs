using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ItemReadyIndicator
    {
        private Building _building;
        private Texture2D _texture;

        public ItemReadyIndicator(Game game, Building building)
        {
            _building = building;
            _texture = Utils.CreateBorderEllipseTexture(
                game.GraphicsDevice,
                building.Width * Constants.TileSize * 2,
                building.Width * Constants.TileSize,
                Color.White
            );
        }

        public void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch, Team team)
        {
            var config = ConfigurationManager.GetConfig().UI.ItemReadyIndicator;
            var maxScale = config.MaxScale;
            var minScale = config.MinScale;
            var animationSpeed = config.AnimationSpeed;

            var scale = minScale;
            var totalSeconds = gameTime.TotalGameTime.TotalSeconds;
            scale += (maxScale - minScale) * ((float) Math.Sin(totalSeconds) + 1 ) * 0.5f;

            var middlePoint = new Vector2(
                (float) (_building.SquareX + _building.Width * 0.5),
                (float) (_building.SquareY + _building.Height * 0.8)
            ) * Constants.TileSize;

            spriteBatch.DrawCenter(
                _texture,
                middlePoint,
                team.Color,
                scale,
                layer: LayerManager.GetItemReadyIndicatorLayer()
            );
        }

    }
}
