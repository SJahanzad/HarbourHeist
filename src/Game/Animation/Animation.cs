using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public abstract class Animation
    {
        protected virtual bool Active { get; set; }
        public abstract void Update(GameTime gameTime);

        public abstract void Draw(SpriteBatchWrapper spriteBatch, GameTime gameTime);
        
        public abstract void Start();

        public abstract void Stop();
    }
}