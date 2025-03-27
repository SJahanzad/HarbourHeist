using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class LobbyShip : InteractiveBuilding
    {
        public Team Team { get; }
        private Texture2D texture { get; set; }

        public LobbyShip(GameLabGame game, int squareX, int squareY, Team team) 
            : base(game, squareX, squareY, 1, 1)
        {
            Team = team;
            texture = Team.TeamNumber == 0 ? Art.LobbyShipDark : Art.LobbyShipLight;
        }

        public override void Update(GameTime gameTime)
        {
            // Do nothing
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            base.Draw(spriteBatch, texture);
        }
    }
}

