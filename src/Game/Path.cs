using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class Path : Building
    {
        public override bool Solid { get; } = false;

        public Path(int squareX, int squareY, int width, int height) : base(squareX, squareY, width, height)
        {
            this.Solid = false;
        }

        public override void LoadContent(GameLabGame game)
        {
            _texture = Utils.CreateRectangleTexture(
                game.GraphicsDevice,
                game.SquareSize,
                game.SquareSize,
                Color.LightGray
            );
        }

        public override void Draw(GameLabGame game, SpriteBatchWrapper spriteBatch)
        {
            Vector2 position = new Vector2(SquareX, SquareY) * game.SquareSize;
            spriteBatch.Draw(_texture, position, Color.White);
        }

        public override void Update(GameTime gameTime, GameLabGame game)
        {
            throw new System.NotImplementedException();
        }
    }
}
