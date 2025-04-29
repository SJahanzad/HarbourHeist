using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class FishAnimation : Animation
    {
        AnimatedSprite AnimatedSprite { get; set; }
        private Vector2 Position { get; set; }

        public FishAnimation(Vector2 position, GameTime gameTime)
        {
            Position = position;
            AnimatedSprite = new AnimatedSprite(Art.FishAnimation, "default");
            StartTime = (float)gameTime.TotalGameTime.TotalSeconds;
            LifeTime = 3 * 4 * ConfigurationManager.GetConfig().Animation.fishFrameDuration;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            AnimatedSprite.Update(gameTime);
        }

        public override void Draw(SpriteBatchWrapper spriteBatchWrapper, GameTime gameTime)
        {
            spriteBatchWrapper.DrawAnimated(
                AnimatedSprite,
                Position,
                Vector2.One,
                Color.White
            );
        }
    }
}
