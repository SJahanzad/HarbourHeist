using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class Bubbles : Animation
    {
        private readonly float LifeTime = 6 * ConfigurationManager.GetConfig().Animation.bubblesFrameDuration;

        AnimatedSprite AnimatedSprite { get; set; }
        private Vector2 Position { get; set; }
        private float StartTime { get; set; }

        public Bubbles(Vector2 position, GameTime gameTime)
        {
            Position = position;
            AnimatedSprite = new AnimatedSprite(Art.BubblesAnimation, "default");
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
