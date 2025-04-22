using System;
using System.Reflection.Metadata;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class PlayerInfo
    {
        private GameLabGame Game { get; set; }

        public PlayerInfo(GameLabGame game)
        {
            Game = game;
        }

        public void Draw(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            Vector2 position1 = new Vector2(20, 20);
            Vector2 position2 = new Vector2(Game.CurrentMapManager.PixelWidth + Constants.TileSize - 80 - 20, 20);
            DrawUI(spriteBatch, 0, position1);
            DrawUI(spriteBatch, 1, position2);
        }

        private void DrawUI(SpriteBatchWrapper spriteBatch, int teamIndex, Vector2 backgroundPosition)
         {
            // Background
            Rectangle dest = new Rectangle((int)backgroundPosition.X, (int)backgroundPosition.Y, 80, 100);
            spriteBatch.Draw(Art.UI, dest, Color.White*0.5f);

            // Team text
            Vector2 textPosition = new Vector2(
                backgroundPosition.X + 10,
                backgroundPosition.Y + 0
            );
            spriteBatch.DrawString(Art.Font, $"Team {teamIndex}", textPosition, Color.White);

            Vector2 currentPlayerPosition = new Vector2(
                backgroundPosition.X + 10,
                backgroundPosition.Y + 30
            );
            foreach(Player player in Game.Players){

                if (player.Team.TeamNumber != teamIndex) continue;

                //draw stuff
                spriteBatch.DrawString(Art.Font, $"P{player._playerNumber}", currentPlayerPosition, Color.White, 0.75f);
                
                Vector2 powerUpPosition = new Vector2(
                    currentPlayerPosition.X + 30,
                    currentPlayerPosition.Y
                );
                ItemDrawer.DrawForPowerUp(spriteBatch, player.PowerUpManager.CollectedPowerUp, powerUpPosition, player.PowerUpManager.PercentRemaining);

                currentPlayerPosition.Y += 30;
            }

        }
    }
}
