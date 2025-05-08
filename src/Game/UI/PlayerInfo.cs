using System.Collections.Generic;
using System.Runtime.CompilerServices;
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
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            Vector2 size = Vector2.One*itemIconSize*3;
            int screenHeight = Game.CurrentMapManager.PixelHeight;
            int screenWidth = Game.CurrentMapManager.PixelWidth;
            Vector2 position1 = new Vector2(100, screenHeight - size.Y);
            Vector2 position2 = new Vector2(screenWidth - screenWidth/3 - 50, screenHeight - size.Y);
            int scrollLength = Game.GameState == GameState.Lobby ? 0 : 2;
            DrawUI(spriteBatch, 0, position1, size, scrollLength);
            DrawUI(spriteBatch, 1, position2, size, scrollLength);
        }

        private void DrawUI(SpriteBatchWrapper spriteBatch, int teamIndex, Vector2 backgroundPosition, Vector2 backgroundSize, int scrollLength)
        {
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            
            // Background
            Rectangle current = new Rectangle((int) backgroundPosition.X, (int)backgroundPosition.Y, (int) backgroundSize.Y, (int) backgroundSize.Y);
            var baseLayer = LayerManager.GetOverlayUILayer();
            spriteBatch.Draw(Art.UILeftEdge, current, Color.White, layer: baseLayer);
            current.X += (int) backgroundSize.Y;
            for (int i = 0; i < scrollLength; i++)
            {
                spriteBatch.Draw(Art.UIFiller, current, Color.White, layer: baseLayer + i * 0.00001f);
                current.X += (int) backgroundSize.Y;
            }
            spriteBatch.Draw(Art.UIRightEdge, current, Color.White, layer: baseLayer + 0.0001f);
            

            //Indent everything slightly for the scroll
            backgroundPosition.X += itemIconSize/2;
            backgroundPosition.Y += itemIconSize/2;

            // Team text
            /*string teamString = $"Team {teamIndex}";
            Vector2 teamStringSize = Art.Font.MeasureString(teamString);
            Vector2 textPosition = new Vector2(
                backgroundPosition.X,
                backgroundPosition.Y
            );
            spriteBatch.DrawString(
                Art.Font,
                teamString,
                textPosition,
                Color.BurlyWood,
                layer: baseLayer + 0.001f
            );*/

            Vector2 currentPlayerPosition = backgroundPosition;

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
                    teamIndex == 0 ? Color.Black : Color.White,
                    scale: ConfigurationManager.GetConfig().UI.ItemFontScale,
                    layer: baseLayer + 0.001f
                );

                Vector2 powerUpPosition = new Vector2(
                    currentPlayerPosition.X + playerStringSize.X + itemIconSize,
                    currentPlayerPosition.Y
                );

                ItemDrawer.DrawForPowerUp(
                    spriteBatch,
                    player.PowerUpManager.CollectedPowerUp,
                    powerUpPosition,
                    player.PowerUpManager.PercentRemaining,
                    backgroundLayer: baseLayer + 0.002f
                );

                currentPlayerPosition.Y += itemIconSize;
            }
            backgroundPosition.X += Art.Font.MeasureString("P#").X + itemIconSize*3;
            DrawOrders(spriteBatch, backgroundPosition, teamIndex);
        }

        private void DrawOrders(SpriteBatchWrapper spriteBatch, Vector2 startPosition, int teamIndex)
        {
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            var baseLayer = LayerManager.GetOverlayUILayer();
            if(Game.GameState == GameState.Lobby)
            {
                return;
            }
            // Draw items in ship storage
            int i = 0;
            Ship teamShip = teamIndex == 0 ? Game.CurrentMapManager.Ship0 : Game.CurrentMapManager.Ship1;
            var orderList = teamShip._orderList;
            var storage = teamShip.Storage;

            foreach (KeyValuePair<Item, int> entry in orderList)
            {
                Item item = entry.Key;
                int requiredCount = entry.Value;
                int currentCount = storage.TryGetValue(item, out int count) ? count : 0;

                Vector2 itemPosition = startPosition + new Vector2(0, itemIconSize/2);
                ItemDrawer.Draw(
                    spriteBatch,
                    item,
                    itemPosition,
                    layer: baseLayer + 0.001f
                );
                // Draw how many more of this item is needed
                float fontScale = ConfigurationManager.GetConfig().UI.ItemFontScale;
                int remaining = requiredCount - currentCount;
                string countString = remaining <= 0 ? "-" : remaining.ToString();
                Vector2 stringSize = Art.Font.MeasureString(countString) * fontScale;
                Vector2 stringPosition = new Vector2(
                    itemPosition.X - stringSize.X/2,
                    itemPosition.Y + itemIconSize - stringSize.Y/2
                );
                spriteBatch.DrawString(
                    Art.Font,
                    countString,
                    stringPosition,
                    teamIndex == 0 ? Color.Black : Color.White,
                    fontScale,
                    layer: baseLayer + 0.002f
                );

                startPosition.X += itemIconSize;
                i++;
            }
        }
    }
}
