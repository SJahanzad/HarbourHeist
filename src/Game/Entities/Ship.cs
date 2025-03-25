using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class Ship : InteractiveBuilding
    {

        // items stored in the ship
        private Dictionary<Item, int> storage;

        private Dictionary<Item, int> _orderList;
        public int TeamIndex { get; private set;}
        public bool IsReady { get; set; }

        public Ship(
            GameLabGame game,
            int squareX,
            int squareY,
            int teamIndex
        ) : base(
                game, 
                squareX, 
                squareY, 
                ConfigurationManager.GetConfig().ShipWidth,
                ConfigurationManager.GetConfig().ShipHeight
            )
        {

            _orderList = ConvertToEnumDictionary(
                ConfigurationManager.GetConfig().OrderList
            );
            
            storage = new Dictionary<Item, int>();

            foreach (Item item in _orderList.Keys)
            {
                storage[item] = 0;
            }

            TeamIndex = teamIndex;

        }

        public static Dictionary<Item, int> ConvertToEnumDictionary(Dictionary<string, int> input)
        {
            var result = new Dictionary<Item, int>();

            foreach (var kvp in input)
            {
                if (Enum.TryParse(kvp.Key, out Item item))
                {
                    result[item] = kvp.Value;
                }
            }
            return result;
        }

        public override void Update(GameTime gameTime) {
            
            //Check if all orders are satisfied
            IsReady = _orderList.All(kvp => storage.TryGetValue(kvp.Key, out int value) && value >= kvp.Value);
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            Vector2 position = new Vector2(SquareX, SquareY) * _game.SquareSize;

            //Draw ship
            var texture = TeamIndex == 0 ? Art.ShipDark : Art.ShipLight;
            base.Draw(spriteBatch, texture);

            // Draw items in ship storage
            int i = 0;
            Vector2 storagePosition = Vector2.Zero;
            if (_game.CurrentMapManager != null)
            {
                storagePosition = _game.CurrentMapManager.OrderListLocations[TeamIndex];
            }
            else
            {
                storagePosition = position + new Vector2(ItemDrawer.ITEM_ICON_HEIGHT, ItemDrawer.ITEM_ICON_HEIGHT);
            }

            foreach (KeyValuePair<Item, int> entry in _orderList)
            {
                Item item = entry.Key;
                int requiredCount = entry.Value;
                int currentCount = storage.TryGetValue(item, out int count) ? count : 0;

                ItemDrawer.Draw(
                    spriteBatch,
                    item,
                    storagePosition + new Vector2(ItemDrawer.ITEM_ICON_HEIGHT * 2, 0) * i,
                    false
                );

                // Draw count
                spriteBatch.DrawString(
                    Art.Font,
                    currentCount.ToString() + "/" + requiredCount.ToString(),
                    storagePosition + new Vector2(ItemDrawer.ITEM_ICON_HEIGHT * 2, 0) * i + Vector2.One * 5,
                    Color.Black
                );

                i++;
            }
        }

        /**
         * Drop off an item at the ship.
         */
        public bool DropOff(GameTime gameTime, Player player, Item item)
        {   
            // Check if the player belongs to the same team as this ship.
            if (player.Team.TeamNumber != this.TeamIndex)
            {
                return false;
            }

            // Check if the ship can store the item
            if (!storage.ContainsKey(item))
            {
                return false;
            }

            player.Team.AddBagItem(item);
            
            // TODO: do not allow dropoff of items not on the orderlist or more than on the orderlist
            
            // Workshop can store the item
            storage[item]++;

            return true;
        }
    }
}
