using Microsoft.Xna.Framework;

namespace GameLab
{
    public class GenericBuilding : Building
    {
        public override bool Solid { get; } = true;
        private int _sourceX;
        private int _sourceY;

        public GenericBuilding(
            GameLabGame game, int squareX, int squareY, int tilesetX, int tilesetY
        ) 
            : base(game, squareX, squareY, 1, 1)
        {
            _sourceX = tilesetX * Constants.TileSize;
            _sourceY = tilesetY * Constants.TileSize;
        }

        public override void Update(GameTime gameTime)
        {
            // Do nothing
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch, bool drawFlags = true)
        {
            Vector2 position = new Vector2(SquareX, SquareY) * Constants.TileSize;
            var layer = LayerManager.GetEntityLayer(position + Vector2.UnitY * Constants.TileSize * Height);

            // Do nothing
            spriteBatch.Draw(
                Art.GenericBuildings,
                new Vector2(SquareX, SquareY) * Constants.TileSize,
                new Rectangle(_sourceX, _sourceY, Constants.TileSize, Constants.TileSize),
                Color.White,
                layer: layer
            );
        }
    }
}
