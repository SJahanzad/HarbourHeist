using Microsoft.Xna.Framework;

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
            Vector2 position = new Vector2(SquareX, SquareY) * _game.SquareSize;
            spriteBatch.Draw(
                Art.Water, 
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
        }
    }
}
