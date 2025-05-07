using Microsoft.Xna.Framework;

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
            Vector2 position1 = new Vector2(30, Game.CurrentMapManager.PixelHeight - Constants.TileSize*3);
            Vector2 position2 = new Vector2(Game.CurrentMapManager.PixelWidth + Constants.TileSize - 80 - 30, Game.CurrentMapManager.PixelHeight - Constants.TileSize*3);
            DrawUI(spriteBatch, 0, position1);
            DrawUI(spriteBatch, 1, position2);
        }

        private void DrawUI(SpriteBatchWrapper spriteBatch, int teamIndex, Vector2 backgroundPosition)
        {
            // Background
            Rectangle dest = new Rectangle((int)backgroundPosition.X, (int)backgroundPosition.Y, 80, 100);
            var baseLayer = LayerManager.GetOverlayUILayer();
            spriteBatch.Draw(Art.UI, dest, Color.White, layer: baseLayer);

            // Team text
            string teamString = $"Team {teamIndex}";
            Vector2 teamStringSize = Art.Font.MeasureString(teamString);
            Vector2 textPosition = new Vector2(
                backgroundPosition.X + (80 - teamStringSize.X) / 2,
                backgroundPosition.Y + 10
            );
            
            spriteBatch.DrawString(
                Art.Font,
                teamString,
                textPosition,
                Color.BurlyWood,
                layer: baseLayer + 0.001f
            );

            Vector2 currentPlayerPosition = new Vector2(
                backgroundPosition.X + 20,
                backgroundPosition.Y + 30
            );
            foreach (Player player in Game.Players)
            {
                if (!player.IsActive) 
                    continue;
                    
                if (player.Team.TeamNumber != teamIndex) continue;

                //draw stuff
                string playerString = $"P{player._playerNumber}";
                Vector2 playerStringSize = Art.Font.MeasureString(playerString);
                spriteBatch.DrawString(
                    Art.Font,
                    playerString,
                    currentPlayerPosition,
                    Color.BurlyWood,
                    scale: 1f,
                    layer: baseLayer + 0.001f
                );

                int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
                Vector2 powerUpPosition = new Vector2(
                    currentPlayerPosition.X + 15,
                    currentPlayerPosition.Y - itemIconSize/2 + playerStringSize.Y/2
                );
                ItemDrawer.DrawForPowerUp(
                    spriteBatch,
                    player.PowerUpManager.CollectedPowerUp,
                    powerUpPosition,
                    player.PowerUpManager.PercentRemaining,
                    backgroundLayer: baseLayer + 0.002f
                );

                currentPlayerPosition.Y += 30;
            }

        }
    }
}
