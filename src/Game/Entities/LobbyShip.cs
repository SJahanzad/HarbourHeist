using Microsoft.Xna.Framework;

namespace GameLab
{
    public class LobbyShip : InteractiveBuilding
    {
        public Team Team { get; }

        public LobbyShip(GameLabGame game, int squareX, int squareY, Team team) 
            : base(game, squareX, squareY, 1, 1)
        {
            Team = team;
        }

        public override void Update(GameTime gameTime)
        {
            // Do nothing
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            var texture = Team.TeamNumber == 0 ? Art.LobbyShip0 : Art.LobbyShip1;
            base.Draw(spriteBatch, texture);
        }


        // public override void Interact(GameTime gameTime)
        // {
        //     
        // }
    }
}

