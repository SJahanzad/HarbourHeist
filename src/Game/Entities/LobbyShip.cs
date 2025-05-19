using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;
using Physics = nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Dynamics;

namespace GameLab
{
    public class LobbyShip : InteractiveBuilding
    {
        public Team Team { get; }
        private Texture2D texture { get; set; }
        private AnimatedSprite AnimatedSprite { get; set; }

        public LobbyShip(GameLabGame game, int squareX, int squareY, int width, int height, Team team)
            : base(game, squareX, squareY, width, height)
        {
            Team = team;
            AnimatedSprite = new AnimatedSprite(
                Team.TeamNumber == 0 ? Art.LobbyShipDark : Art.LobbyShipLight,
                "idle"
            );
        }

        public override void Update(GameTime gameTime)
        {
            AnimatedSprite.Update(gameTime);
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch, bool drawFlags = true)
        {
            base.DrawAnimated(spriteBatch, AnimatedSprite, layer: LayerManager.GetEntityLayer(new Vector2(SquareX, SquareY) * Constants.TileSize));
        }

        public void AddToWorld()
        {
            var tileSize = Constants.TileSize;

            var body = _game.World.CreateRectangle(
                Width,
                1,
                1f,
                new Physics.Vector2(
                    SquareX + Width * 0.5f,
                    SquareY + 0.5f
                ),
                0f,
                BodyType.Static
            );
        }
    }
}

