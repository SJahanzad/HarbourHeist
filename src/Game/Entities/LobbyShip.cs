using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class LobbyShip : InteractiveBuilding
    {
        public Team Team { get; }
        private Texture2D texture { get; set; }
        private AnimatedSprite AnimatedSprite { get; set; }

        public LobbyShip(GameLabGame game, int squareX, int squareY, Team team) 
            : base(game, squareX, squareY, 2, 2)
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

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            base.DrawAnimated(spriteBatch, AnimatedSprite);
        }
    }
}

