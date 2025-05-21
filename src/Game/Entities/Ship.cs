using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;
using nkast.Aether.Physics2D.Dynamics;
using Physics = nkast.Aether.Physics2D.Common;

namespace GameLab
{
    public class Ship : InteractiveBuilding
    {

        // items stored in the ship
        public Dictionary<Item, int> Storage;

        public Dictionary<Item, int> OrderList; // for PlayerInfo UI orderlist drawing. change to property
        public Dictionary<Item, int> deltaOrderList;
        public int TeamIndex { get; private set;}
        public bool IsReady { get; set; }
        private AnimatedSprite AnimatedSprite { get; set; }

        public Ship(
            GameLabGame game,
            int squareX,
            int squareY,
            int width, 
            int height,
            int teamIndex,
            string? mapName
        ) : base(
                game, 
                squareX, 
                squareY, 
                width,
                height
            )
        {

            OrderList = Utils.ConvertToEnumDictionary(
                ConfigurationManager.GetConfig().OrderList
            );
            deltaOrderList = OrderList; //track progress on orderlist in both ways
            
            if (mapName == "tutorial") {
                OrderList = new Dictionary<Item, int>();
                OrderList[Item.EmptyBarrel] = 2;
            }
            
            Storage = new Dictionary<Item, int>();

            foreach (Item item in OrderList.Keys)
            {
                Storage[item] = 0;
            }

            TeamIndex = teamIndex;

            AnimatedSprite = new AnimatedSprite(TeamIndex == 0 ? Art.ShipDark : Art.ShipLight, "idle");
        }

        public override void Update(GameTime gameTime) {
            
            //Check if all orders are satisfied
            IsReady = OrderList.All(kvp => Storage.TryGetValue(kvp.Key, out int value) && value >= kvp.Value);
            AnimatedSprite.Update(gameTime);
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch, bool drawFlags = true)
        {
            //Draw ship
            base.DrawAnimated(spriteBatch, AnimatedSprite, layer: LayerManager.GetEntityLayer(new Vector2(SquareX, SquareY) * Constants.TileSize));   
        }

        private void DrawOrder(SpriteBatchWrapper spriteBatch){
            Vector2 position = new Vector2(SquareX, SquareY) * Constants.TileSize;

            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            float fontScale = ConfigurationManager.GetConfig().UI.ItemFontScale;
            // Draw items in ship storage
            int i = 0;
            Vector2 storagePosition = Vector2.Zero;
            if (_game.CurrentMapManager != null)
            {
                storagePosition = _game.CurrentMapManager.OrderListLocations[TeamIndex];
            }
            else
            {
                storagePosition = position + new Vector2(itemIconSize, itemIconSize);
            }

            foreach (KeyValuePair<Item, int> entry in OrderList)
            {
                Item item = entry.Key;
                int requiredCount = entry.Value;
                int currentCount = Storage.TryGetValue(item, out int count) ? count : 0;

                // Draw item
                ItemDrawer.Draw(
                    spriteBatch,
                    item,
                    storagePosition + new Vector2(itemIconSize * i, 0),
                    layer: LayerManager.GetOrderlistItemLayer()
                );

                // Draw how many more of this item is needed
                int remaining = requiredCount - currentCount;
                string countString = remaining <= 0 ? "-" : remaining.ToString();
                Vector2 stringSize = Art.Font.MeasureString(countString) * fontScale;
                Vector2 stringPosition = new(
                    storagePosition.X - stringSize.X/2,
                    storagePosition.Y - itemIconSize - stringSize.Y/2
                );

                spriteBatch.DrawString(
                    Art.Font,
                    countString,
                    stringPosition + new Vector2(i * itemIconSize, 0),
                    Color.Black,
                    fontScale,
                    layer: LayerManager.GetOrderlistItemLayer()
                );

                i++;
            }
        }

        //returns the distance of the ship to a position on the map
        public float GetDistance(Vector2 vec) {
            Vector2 position = new Vector2(SquareX, SquareY) * Constants.TileSize;

            float dX = vec.X - position.X;
            float dY = vec.Y - position.Y;
            return (float)Math.Sqrt(dX * dX + dY * dY);

        }

        /**
         * Drop off an item at the ship.
         */
        public int DropOff(GameTime gameTime, Player player, int itemIndex)
        {   
            // Check if the player belongs to the same team as this ship.
            if (player.Team.TeamNumber != this.TeamIndex)
            {
                return -1;
            }

            Item[] playerInventory = player.Inventory;
            Item item;
            int successfulDropOff = -1;
            for (int i = 0; i < playerInventory.Length; i++) {
                item = playerInventory[(itemIndex + i) % playerInventory.Length];
                if (item == Item.None) {
                    continue;
                }

                // Check if the ship can store the item
                if (!Storage.ContainsKey(item))
                {
                    continue;
                }
                // Do not allow dropoff of items not on the orderlist or more than on the orderlist
                if (deltaOrderList[item] <= 0) {
                    continue;
                }

                player.Team.AddBagItem(item);
                
                // Workshop can store the item
                Storage[item]++;
                deltaOrderList[item]--;
                successfulDropOff = i;
                break;
            }

            return successfulDropOff;
        }

        public void SetOrderList(Dictionary<Item,int> newList)
        {
            OrderList = new Dictionary<Item,int>(newList);
            deltaOrderList = new Dictionary<Item,int>(newList);
            Storage.Clear();
            foreach (var kvp in newList)
            {
                Storage[kvp.Key] = 0;
            }
        }
        
        public void AddToWorld()
        {
            var tileSize = Constants.TileSize;

            var body = _game.World.CreateRectangle(
                Width,
                1,
                1f,
                new Physics.Vector2(
                    SquareX + Width * 0.5f,
                    SquareY + 0.5f
                ),
                0f,
                BodyType.Static
            );
        }
    }
}
