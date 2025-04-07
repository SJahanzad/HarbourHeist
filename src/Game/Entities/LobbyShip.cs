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
            Vector2 position = new Vector2(SquareX, SquareY) * Constants.TileSize;

            // Highlight the building when focused
            // Keep the original color when not focused
            Color normalTint = Color.White;
            Color focusedTint = new Color(255, 255, 255, 128);

            // Draw the building
            spriteBatch.Draw(
                texture,
                new Rectangle(
                    (int) position.X - Constants.TileSize,
                    (int) position.Y  - Constants.TileSize,
                    Constants.TileSize * Width * 2,
                    Constants.TileSize * Height * 2
                ),
                normalTint
            );
            spriteBatch.Draw(
                texture,
                new Rectangle(
                    (int) position.X  - Constants.TileSize,
                    (int) position.Y  - Constants.TileSize,
                    Constants.TileSize * Width * 2,
                    Constants.TileSize * Height * 2
                ),
                Focused ? focusedTint : normalTint
            );

            Focused = false;
        }
    }
}

