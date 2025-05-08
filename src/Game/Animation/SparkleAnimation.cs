using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class SparkleAnimation : Animation
    {
        AnimatedSprite AnimatedSprite { get; set; }
        private Player Player { get; set; }

        public SparkleAnimation(Player player, GameTime gameTime)
        {
            Player = player;
            AnimatedSprite = new AnimatedSprite(Art.SparkleAnimation, "default");
            StartTime = (float)gameTime.TotalGameTime.TotalSeconds;
            LifeTime = 100000;//= 3 * 4 * ConfigurationManager.GetConfig().Animation.fishFrameDuration;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            AnimatedSprite.Update(gameTime);
            if (Player.PowerUpManager.CollectedPowerUp == PowerUp.None)
            {
                Finished = true;
            }
        }

        public override void Draw(SpriteBatchWrapper spriteBatchWrapper, GameTime gameTime)
        {
            spriteBatchWrapper.DrawAnimated(
                AnimatedSprite,
                Player.Position - new Vector2(Constants.TileSize/2, Constants.TileSize),
                LayerManager.GetEntityLayer(Player.Position) + 0.001f
            );
        }
    }
}
