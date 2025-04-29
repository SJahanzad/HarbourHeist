using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public abstract class Animation
    {
        public virtual bool Finished { get; set; } = false;
        public virtual float StartTime { get; set; }
        public virtual float LifeTime { get; set; }
        public virtual void Update(GameTime gameTime)
        {
            if (gameTime.TotalGameTime.TotalSeconds - StartTime > LifeTime)
            {
                Finished = true;
            }
        }
        public abstract void Draw(SpriteBatchWrapper spriteBatch, GameTime gameTime);
    }
}