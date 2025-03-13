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

        public override void Draw(SpriteBatchWrapper spriteBatch)
        {
            Vector2 position = new Vector2(SquareX, SquareY) * _game.SquareSize;
            spriteBatch.Draw(
                Art.Path, 
                new Rectangle(
                    (int) position.X,
                    (int) position.Y,
                    _game.SquareSize * Width,
                    _game.SquareSize * Height
                ), 
                Color.White
            );
        }

        public override void Update(GameTime gameTime)
        {
            throw new System.NotImplementedException();
        }
    }
}
