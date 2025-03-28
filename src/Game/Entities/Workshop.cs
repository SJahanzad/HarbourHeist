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
                    // Replace any previously finished barrel with the new one
                    readyItems.Clear(); 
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
                case WorkshopType.Well:
                    Draw(spriteBatch, Art.Well);
                    break;
                case WorkshopType.Smith:
                    Draw(spriteBatch, Art.Smith);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Unknown workshop type");
            }

            // Adjust drawn sizes according to config
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            float fontScale = ConfigurationManager.GetConfig().UI.ItemFontScale;
            
            Vector2 screenPosition = new Vector2(SquareX, SquareY) * Constants.TileSize;

            // Draw items
            int numberOfItems = storage.Keys.Count + 2;
            Vector2 centeredTopOfWorkshop = new(
                screenPosition.X + Constants.TileSize/2 ,
                screenPosition.Y - itemIconSize/2
            );

            // This vector keeps track of the item display + crafting progress + output bar
            Vector2 centeredTopOfWorkshopShifted = new(
                    centeredTopOfWorkshop.X - (numberOfItems-1)*itemIconSize/2,
                    centeredTopOfWorkshop.Y
                );
            
            if (orders.Count == 0) 
            {
                for (int i = 0; i < _config.Ingredients.Length; i++)
                {
                    Item ingredient = _config.Ingredients[i];

                    // Check the storage value; if 0, draw the icon
                    if (storage.ContainsKey(ingredient) && storage[ingredient] == 0)
                    {
                        // Calculate position for this icon
                        centeredTopOfWorkshopShifted += new Vector2(itemIconSize*i, 0);
                        // Draw the ingredient icon (using your existing ItemDrawer)
                        ItemDrawer.Draw(spriteBatch, ingredient, centeredTopOfWorkshopShifted, true);
                    }
                }
            }
            // int i = 0;
            // foreach (KeyValuePair<Item, int> entry in storage)
            // {
            //     Item item = entry.Key;
            //     int count = entry.Value;
            //     centeredTopOfWorkshopShifted += new Vector2(itemIconSize*i, 0);
            //     // Draw Item
            //     ItemDrawer.Draw(
            //         spriteBatch,
            //         item,
            //         centeredTopOfWorkshopShifted,
            //         true
            //     );

            //     // Draw count
            //     string countString = count.ToString();
            //     Vector2 stringSize = Art.Font.MeasureString(countString) * fontScale;
            //     Vector2 centeredTopOfItems = new(
            //         centeredTopOfWorkshopShifted.X,
            //         centeredTopOfWorkshopShifted.Y - itemIconSize
            //     );
            //     spriteBatch.DrawString(
            //         Art.Font,
            //         count.ToString(),
            //         centeredTopOfItems - new Vector2(stringSize.X/2, stringSize.Y/2),
            //         Color.Black,
            //         fontScale
            //     );

            //     i++;
            // }

            // Show Crafting Progress
            bool progressBarChart = false;
            bool printPercentage = false;
            //TODO: Rename
            Vector2 progressBarPosition = centeredTopOfWorkshopShifted + new Vector2(itemIconSize/2, -itemIconSize/2);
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

                    // Determine the color for the progress pie based on the team of the order
                    Color progressColor = Color.White; 
                    if (orders.Count > 0)
                    {
                        progressColor = orders.Peek().team.TeamNumber == 1 ? Color.White  : Color.Black;
                    }

                    spriteBatch.Draw(
                        Art.PieTextures[index],
                        progressBarPosition,
                        progressColor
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
            // Vector2 readyItemPosition = progressBarPosition + new Vector2(itemIconSize, itemIconSize/2);
            // if (readyItems.Count > 0)
            // {
            //     ItemDrawer.Draw(
            //         spriteBatch,
            //         _config.Output,
            //         readyItemPosition,
            //         true
            //     );

            //     // Draw team number
            //     spriteBatch.DrawString(
            //         Art.Font,
            //         readyItems.Peek().TeamNumber.ToString(),
            //         readyItemPosition + Vector2.One * 5,
            //         Color.Black
            //     );
            // }
            // Draw ready item
            Vector2 readyItemPosition = progressBarPosition + new Vector2(itemIconSize, itemIconSize / 2);
            if (readyItems.Count > 0)
            {
                ItemDrawer.Draw(
                    spriteBatch,
                    _config.Output,
                    readyItemPosition,
                    true
                );

                // Instead of drawing team number text, draw a border around the output item.
                // Decide on a border color based on team. For example, if TeamNumber 1 = white, otherwise black.
                Color borderColor = (readyItems.Peek().TeamNumber == 1) ? Color.White : Color.Black;

                // Calculate the top-left corner of the image
                Vector2 topLeft = readyItemPosition - new Vector2(itemIconSize / 2f, itemIconSize / 2f);

                // Use a smaller border thickness
                int borderThickness = 2;

                // Create a rectangle that exactly matches the image, then shrink it a bit so the border draws inside
                Rectangle borderRect = new Rectangle(
                    (int)topLeft.X,
                    (int)topLeft.Y,
                    itemIconSize,
                    itemIconSize
                );
                // Shrink the rectangle by 2 pixels total (1 on each side)
                borderRect.Inflate(0, 0);



                // Draw top border
                spriteBatch.Draw(Art.Pixel, new Rectangle(borderRect.X, borderRect.Y, borderRect.Width, borderThickness), borderColor);
                // Draw left border
                spriteBatch.Draw(Art.Pixel, new Rectangle(borderRect.X, borderRect.Y, borderThickness, borderRect.Height), borderColor);
                // Draw bottom border
                spriteBatch.Draw(Art.Pixel, new Rectangle(borderRect.X, borderRect.Y + borderRect.Height - borderThickness, borderRect.Width, borderThickness), borderColor);
                // Draw right border
                spriteBatch.Draw(Art.Pixel, new Rectangle(borderRect.X + borderRect.Width - borderThickness, borderRect.Y, borderThickness, borderRect.Height), borderColor);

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
            if (orders.Count > 0)
            {
                return false;
            }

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
