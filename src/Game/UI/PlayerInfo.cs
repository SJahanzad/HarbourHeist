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
            int scrollLength = 0;
            if ((Game.GameState == GameState.InGame || Game.GameState == GameState.GameOver) && Game.CurrentMapManager.Ship0 != null) {
                scrollLength = (Game.CurrentMapManager.Ship0.OrderList.Count+4) / 2;
            } else if (Game.GameState == GameState.Lobby || Game.GameState == GameState.TutorialLobby || scrollLength == 0) {
                scrollLength = 1;
            }
            Vector2 position1 = Game.CurrentMapManager.OrderListLocations[0];
            Vector2 position2 = Game.CurrentMapManager.OrderListLocations[1];
            if (Game.GameState != GameState.TutorialLobby && Game.GameState != GameState.TutorialWorkshop) {
                DrawUI(spriteBatch, 0, position1, Game.CurrentMapManager.OrderListItemSize, scrollLength);
                DrawUI(spriteBatch, 1, position2, Game.CurrentMapManager.OrderListItemSize, scrollLength);
            }
        }

        private void DrawUI(SpriteBatchWrapper spriteBatch, int teamIndex, Vector2 backgroundPosition, Vector2 backgroundSize, int scrollLength)
        {
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            float fontScale = ConfigurationManager.GetConfig().UI.ItemFontScale;

            // Background
            Rectangle current = new Rectangle((int) backgroundPosition.X, (int)backgroundPosition.Y, (int) backgroundSize.Y/2, (int) backgroundSize.Y);
            var baseLayer = LayerManager.GetOverlayUILayer();
            spriteBatch.Draw(Art.UILeftEdge, current, Color.White, layer: baseLayer);
            current.X += (int) backgroundSize.Y/2;
            for (int i = 0; i < scrollLength; i++)
            {
                spriteBatch.Draw(Art.UIFiller, current, Color.White, layer: baseLayer + i * 0.00001f);
                current.X += (int) backgroundSize.Y/2;
            }
            spriteBatch.Draw(Art.UIRightEdge, current, Color.White, layer: baseLayer + 0.0001f);
            
            //Indent everything slightly for the scroll
            backgroundPosition.X += itemIconSize;
            backgroundPosition.Y += itemIconSize/2;

            Vector2 currentPlayerPosition = backgroundPosition;

            foreach (Player player in Game.Players)
            {
                if (!player.IsActive) 
                    continue;
                    
                if (player.Team.TeamNumber != teamIndex) continue;

                //draw stuff
                string playerString = $"P{player._playerNumber}";
                Vector2 playerStringSize = Art.Font.MeasureString(playerString) * fontScale;
                Vector2 playerStringPosition = new Vector2(
                    currentPlayerPosition.X + itemIconSize/2 - playerStringSize.X/2,
                    currentPlayerPosition.Y + itemIconSize/2 - playerStringSize.Y/2
                );
                spriteBatch.DrawString(
                    Art.Font,
                    playerString,
                    playerStringPosition,
                    teamIndex == 0 ? Color.Black : Color.White,
                    scale: fontScale,
                    layer: baseLayer + 0.001f
                );

                Vector2 powerUpPosition = new Vector2(
                    currentPlayerPosition.X + playerStringSize.X,
                    currentPlayerPosition.Y
                );

                ItemDrawer.DrawForPowerUp(
                    spriteBatch,
                    player.PowerUpManager.CollectedPowerUp,
                    powerUpPosition,
                    player.PowerUpManager.PercentRemaining,
                    teamIndex,
                    backgroundLayer: baseLayer + 0.002f
                );

                currentPlayerPosition.Y += itemIconSize;
            }
            backgroundPosition.X += Art.Font.MeasureString("P#").X*fontScale + itemIconSize*1.5f;
            DrawOrders(spriteBatch, backgroundPosition, teamIndex);
        }

        private void DrawOrders(SpriteBatchWrapper spriteBatch, Vector2 startPosition, int teamIndex)
        {
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            float fontScale = ConfigurationManager.GetConfig().UI.ItemFontScale;
            var baseLayer = LayerManager.GetOverlayUILayer();
            if(Game.GameState == GameState.Lobby)
            {
                return;
            }
            // Draw items in ship storage
            int i = 0;
            Ship teamShip = teamIndex == 0 ? Game.CurrentMapManager.Ship0 : Game.CurrentMapManager.Ship1;
            if (teamShip == null) {
                return;
            }

            var orderList = teamShip.OrderList;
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
