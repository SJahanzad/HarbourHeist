using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class BubbleAnimation : Animation
    {
        

        AnimatedSprite AnimatedSprite { get; set; }
        private Vector2 Position { get; set; }

        public BubbleAnimation(Vector2 position, GameTime gameTime)
        {
            Position = position;
            AnimatedSprite = new AnimatedSprite(Art.BubblesAnimation, "default");
            StartTime = (float)gameTime.TotalGameTime.TotalSeconds;
            LifeTime = 6 * ConfigurationManager.GetConfig().Animation.bubblesFrameDuration;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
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
