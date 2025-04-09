using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public abstract class Animation
    {
        public virtual bool Finished { get; set; } = false;
        public abstract void Update(GameTime gameTime);

        public abstract void Draw(SpriteBatchWrapper spriteBatch, GameTime gameTime);
    }
}