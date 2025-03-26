using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class Workshop : InteractiveBuilding
    {
        private class Order
        {
            public Team team;
            public float OrderPlacedTime;
            public float OrderStartTime;
            public float OrderDuration;

            public Order(Team team, float orderPlacedTime, float orderDuration)
            {
                this.team = team;
                this.OrderPlacedTime = orderPlacedTime;
                this.OrderDuration = orderDuration;
                this.OrderStartTime = -1;
            }

            public bool Started(GameTime gameTime)
            {
                return OrderStartTime != -1;
            }

            public bool Complete(GameTime gameTime)
            {
                return 
                    Started(gameTime) &&
                    OrderStartTime + OrderDuration < gameTime.TotalGameTime.TotalSeconds;
            }

            public void Start(GameTime gameTime)
            {
                OrderStartTime = (float)gameTime.TotalGameTime.TotalSeconds;
            }

            public float PercentageComplete(GameTime gameTime)
            {
                if (!Started(gameTime))
                {
                    return 0;
                }

                float timeElapsed = (float) gameTime.TotalGameTime.TotalSeconds - OrderStartTime;
                return timeElapsed / OrderDuration;
            }
        }

        // How many of each ingredient is stored in the building
        private Dictionary<Item, int> storage;

        // Queue of items ready for pickup 
        private Queue<Team> readyItems;

        // The configuration of the workshop
        private WorkshopConfig _config;

        // Queue of orders
        private Queue<Order> orders;

        public Workshop(
            GameLabGame game,
            int squareX,
            int squareY,
            WorkshopConfig config
        ) : base(game, squareX, squareY, config.Width, config.Height)
        {
            _config = config;
            storage = new Dictionary<Item, int>();

            foreach (Item ingredient in _config.Ingredients)
            {
                storage[ingredient] = 0;
            }
            
            readyItems = new Queue<Team>();
            orders = new Queue<Order>();
        }

        public override void Update(GameTime gameTime)
        {
            // Process orders
            if (orders.Count > 0)
            {
                Order order = orders.Peek();
                if (!order.Started(gameTime))
                {
                    System.Console.WriteLine("Crafting started");
                    order.Start(gameTime);
                }

                // Check if order is done
                if (order.Complete(gameTime))
                {
                    System.Console.WriteLine("Crafting complete");
                    readyItems.Enqueue(order.team);
                    orders.Dequeue();
                }
            }
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            switch (_config.Type)
            {
                case WorkshopType.Cooper:
                    Draw(spriteBatch, Art.Cooper);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Unknown workshop type");
            }

            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            float fontScale = ConfigurationManager.GetConfig().UI.ItemFontScale;
            
            Vector2 position = new Vector2(SquareX, SquareY) * Constants.TileSize;

            int numberOfItems = storage.Keys.Count;
            // Draw items
            Vector2 storagePosition = new(
                position.X + Constants.TileSize/2 - (numberOfItems-1)*itemIconSize/2,
                position.Y - itemIconSize/2
            );

            int i = 0;
            foreach (KeyValuePair<Item, int> entry in storage)
            {
                Item item = entry.Key;
                int count = entry.Value;

                // Draw Item
                ItemDrawer.Draw(
                    spriteBatch,
                    item,
                    storagePosition + new Vector2(itemIconSize, 0) * i,
                    true
                );

                // Draw count - note that "storagePosition" is at the center of the item drawn
                string countString = count.ToString();
                Vector2 stringSize = Art.Font.MeasureString(countString) * fontScale;
                Vector2 stringPosition = new(
                    storagePosition.X - stringSize.X/2,
                    storagePosition.Y - itemIconSize - stringSize.Y/2
                );
                spriteBatch.DrawString(
                    Art.Font,
                    count.ToString(),
                    stringPosition + new Vector2(i * itemIconSize, 0),
                    Color.Black,
                    fontScale
                );

                i++;
            }

            // Show Crafting Progress
            bool progressBarChart = false;
            bool printPercentage = false;
            Vector2 progressBarPosition = position - new Vector2(0, 3*itemIconSize);
            if (orders.Count > 0)
            {
                Order order = orders.Peek();
                float percentage = order.PercentageComplete(gameTime);

                //decide between progress display types
                if(progressBarChart) { //progress bar

                    // Bar size
                    int barWidth = 20;
                    int barHeight = 8;

                    // Background bar (gray)
                    spriteBatch.Draw(
                        Art.Pixel, // 1x1 white pixel texture — see note below
                        new Rectangle(
                            (int)progressBarPosition.X,
                            ((int)progressBarPosition.Y - 30),
                            barWidth,
                            barHeight
                        ),
                        Color.Gray
                    );

                    // Filled portion (blue)
                    spriteBatch.Draw(
                        Art.Pixel,
                        new Rectangle(
                            (int)progressBarPosition.X,
                            ((int)progressBarPosition.Y-30),
                            (int)(barWidth * MathHelper.Clamp(percentage, 0f, 1f)),
                            barHeight
                        ),
                        Color.CornflowerBlue
                    );
                } 
                else
                { //progress pie
                    // try to center over building
                    //progressBarPosition.Y = progressBarPosition.Y - 7;
                    // progressBarPosition.X = progressBarPosition.X + 2;
                    int index = (int)(MathHelper.Clamp(percentage, 0f, 1f) * 10);
                    spriteBatch.Draw(
                        Art.PieTextures[index],
                        progressBarPosition,
                        Color.White
                    );  
                }

                if(printPercentage) {
                    spriteBatch.DrawString(
                        Art.Font,
                        (percentage * 100).ToString("0") + "%",
                        progressBarPosition,
                        Color.Black
                    );
                }
            }

            // Draw ready item
            Vector2 readyItemPosition = progressBarPosition + Vector2.UnitY * itemIconSize;
            if (readyItems.Count > 0)
            {
                ItemDrawer.Draw(
                    spriteBatch,
                    _config.Output,
                    readyItemPosition,
                    true
                );

                // Draw team number
                spriteBatch.DrawString(
                    Art.Font,
                    readyItems.Peek().TeamNumber.ToString(),
                    readyItemPosition + Vector2.One * 5,
                    Color.Black
                );
            }
        }

        /**
         * Drop off an item at the workshop.
         * 
         * @param player The player picking up the item
         * @return The item picked up, or null if no item is available
         */
        public bool DropOff(GameTime gameTime, Player player, Item item)
        {
            // Check if the workshop can store the item
            if (!storage.ContainsKey(item) || storage[item] >= _config.StorageLimit)
            {
                return false;
            }
            
            // Workshop can store the item
            storage[item]++;

            // Check if the workshop has all the ingredients to start crafting
            bool allIngredientsAvailable = true;
            foreach (Item ingredient in _config.Ingredients)
            {
                if (!storage.ContainsKey(ingredient) || storage[ingredient] == 0)
                {
                    allIngredientsAvailable = false;
                    break;
                }
            }

            if (allIngredientsAvailable)
            {
                // Start crafting
                float duration = _config.CraftingDuration;
                orders.Enqueue(
                    new Order(
                        player.Team, 
                        (float) gameTime.TotalGameTime.TotalSeconds, 
                        duration
                    )
                );
                System.Console.WriteLine("Crafting started");

                // Remove ingredients from storage
                foreach (Item ingredient in _config.Ingredients)
                {
                    storage[ingredient]--;
                }
            }

            return true;
        }

        /**
         * Pick up an item from the workshop.
         * 
         * @param player The player picking up the item
         * @return The item picked up, or Item.None if no item is available
         */
        public Item PickUp(Player player)
        {
            // Check if there is an item ready for pickup
            if (readyItems.Count == 0)
            {
                return Item.None;
            }

            // Check if the player is on the correct team
            Team team = readyItems.Peek();
            if (team != player.Team)
            {
                return Item.None;
            }

            // Player is on the correct team
            readyItems.Dequeue();
            return _config.Output;
        }
    }
}
