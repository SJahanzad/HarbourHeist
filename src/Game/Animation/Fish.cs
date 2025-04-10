using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class Fish : Animation
    {
        private readonly float LifeTime = 3 * 4 * ConfigurationManager.GetConfig().Animation.fishFrameDuration;
        AnimatedSprite AnimatedSprite { get; set; }
        private Vector2 Position { get; set; }
        private float StartTime { get; set; }

        public Fish(Vector2 position, GameTime gameTime)
        {
            Position = position;
            AnimatedSprite = new AnimatedSprite(Art.FishAnimation, "default");
            StartTime = (float)gameTime.TotalGameTime.TotalSeconds;
        }

        public override void Update(GameTime gameTime)
        {
            if (gameTime.TotalGameTime.TotalSeconds - StartTime > LifeTime)
            {
                Finished = true;
            }
            AnimatedSprite.Update(gameTime);
        }

        public override void Draw(SpriteBatchWrapper spriteBatchWrapper, GameTime gameTime)
        {
            if (Finished) return;
            spriteBatchWrapper.DrawAnimated(
                AnimatedSprite,
                Position,
                Vector2.One,
                Color.White
            );
        }
    }
}
