using Microsoft.Xna.Framework;

namespace GameLab
{
    public class Path : Building
    {
        public override bool Solid { get; } = false;

        public Path(int squareX, int squareY, int width, int height) : base(squareX, squareY, width, height)
        {
            this.Solid = false;
        }

        public override void Draw(GameLabGame game, SpriteBatchWrapper spriteBatch)
        {
            Vector2 position = new Vector2(SquareX, SquareY) * game.SquareSize;
            spriteBatch.Draw(
                Art.Path, 
                new Rectangle(
                    (int) position.X,
                    (int) position.Y,
                    game.SquareSize * Width,
                    game.SquareSize * Height
                ), 
                Color.White
            );
        }

        public override void Update(GameTime gameTime, GameLabGame game)
        {
            throw new System.NotImplementedException();
        }
    }
}
