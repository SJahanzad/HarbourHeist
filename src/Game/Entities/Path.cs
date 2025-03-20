using Microsoft.Xna.Framework;

namespace GameLab
{
    public class Path : Building
    {
        public override bool Solid { get; } = false;

        public Path(
            GameLabGame game,
            int squareX,
            int squareY,
            int width,
            int height
        ) : base(game, squareX, squareY, width, height)
        {
            this.Solid = false;
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            // Don't need to do anything because this is handled by the TiledMapRenderer
        }

        public override void Update(GameTime gameTime)
        {
        }
    }
}
