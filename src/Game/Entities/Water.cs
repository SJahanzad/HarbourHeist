using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Dynamics;
using AetherPhysics = nkast.Aether.Physics2D.Common;

namespace GameLab
{
    public class Water : Building
    {
        public override bool Solid { get; } = true;

        public Water(
            GameLabGame game,
            int squareX,
            int squareY,
            int width,
            int height
        ) : base(game, squareX, squareY, width, height)
        {
            this.Solid = true;
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            // Don't need to do anthign because this is handled by the TiledMapRenderer
        }

        public override void Update(GameTime gameTime)
        {
        }
    }
}
