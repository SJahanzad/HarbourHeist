using Microsoft.Xna.Framework;

namespace GameLab
{
    public class GenericBuilding : Building
    {
        public override bool Solid { get; } = true;

        public GenericBuilding(
            GameLabGame game, int squareX, int squareY, int width, int height
        ) 
            : base(game, squareX, squareY, width, height)
        {
        }

        public override void Update(GameTime gameTime)
        {
            // Do nothing
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            // Do nothing
        }
    }
}
