using System.Collections.Generic;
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
            int vertOffset = 10;
            Vector2 position1 = new Vector2(30, Game.CurrentMapManager.PixelHeight - Constants.TileSize*vertOffset);
            Vector2 position2 = new Vector2(Game.CurrentMapManager.PixelWidth + Constants.TileSize - 80 - 30, Game.CurrentMapManager.PixelHeight - Constants.TileSize*vertOffset);
            DrawUI(spriteBatch, 0, position1);
            DrawUI(spriteBatch, 1, position2);
        }

        private void DrawUI(SpriteBatchWrapper spriteBatch, int teamIndex, Vector2 backgroundPosition)
        {
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            // Background
            Rectangle dest = new Rectangle((int)backgroundPosition.X, (int)backgroundPosition.Y, 80, Constants.TileSize*10);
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
            currentPlayerPosition.X += itemIconSize/2;
            currentPlayerPosition.Y += itemIconSize/2;
            DrawOrders(spriteBatch, currentPlayerPosition, teamIndex);
        }

        private void DrawOrders(SpriteBatchWrapper spriteBatch, Vector2 startPos, int teamIndex)
        {
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            var baseLayer = LayerManager.GetOverlayUILayer();
            if(Game.GameState == GameState.Lobby)
            {
                return;
            }
            // Draw items in ship storage
            int i = 0;
            Vector2 storagePosition = startPos;
            Ship teamShip = teamIndex == 0 ? Game.CurrentMapManager.Ship0 : Game.CurrentMapManager.Ship1;
            var orderList = teamShip._orderList;
            var storage = teamShip.Storage;

            foreach (KeyValuePair<Item, int> entry in orderList)
            {
                Item item = entry.Key;
                int requiredCount = entry.Value;
                int currentCount = storage.TryGetValue(item, out int count) ? count : 0;

                // Draw item
                ItemDrawer.Draw(
                    spriteBatch,
                    item,
                    storagePosition,
                    layer: baseLayer + 0.001f
                );

                // Draw how many more of this item is needed
                float fontScale = ConfigurationManager.GetConfig().UI.ItemFontScale;
                int remaining = requiredCount - currentCount;
                string countString = remaining <= 0 ? "-" : remaining.ToString();
                Vector2 stringSize = Art.Font.MeasureString(countString) * fontScale;
                Vector2 stringPosition = new(
                    storagePosition.X + itemIconSize/2,
                    storagePosition.Y - stringSize.Y/2
                );
                spriteBatch.DrawString(
                    Art.Font,
                    countString,
                    stringPosition,
                    Color.Black,
                    fontScale,
                    layer: baseLayer + 0.001f
                );

                storagePosition.Y += itemIconSize;
                i++;
            }
        }
    }
}
