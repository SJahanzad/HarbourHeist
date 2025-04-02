using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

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

        // Keep track of required ingredients
        private Item[] _ingredients;
        private List<Item> _currentRequiredIngredients;
        private List<RequiredIngredientIndicator> _requiredIngredientIndicators;

        // Progress bar
        private WorkshopProgressBar _progressBar;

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

            _currentRequiredIngredients = new List<Item>();
            _requiredIngredientIndicators = new List<RequiredIngredientIndicator>();

            foreach (Item ingredient in _config.Ingredients)
            {
                _currentRequiredIngredients.Add(ingredient);
                _requiredIngredientIndicators.Add(new RequiredIngredientIndicator(ingredient));
            }
            
            readyItems = new Queue<Team>();
            orders = new Queue<Order>();

            // Progress bar
            var buildingWidth = Constants.TileSize * Width;
            var progressBarConfig = ConfigurationManager.GetConfig().UI.WorkshopProgressBar;
            var margin = new Vector2(0, - (progressBarConfig.Height + progressBarConfig.MarginBottom));

            _progressBar = new WorkshopProgressBar(
                new Vector2(squareX, squareY) * Constants.TileSize + margin,
                buildingWidth,
                new Color(52, 94, 235)
            );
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

                    if (orders.Count == 0)
                    {
                        // Reset required ingredients
                        foreach (Item ingredient in _config.Ingredients)
                        {
                            _currentRequiredIngredients.Add(ingredient);
                            _requiredIngredientIndicators.Add(new RequiredIngredientIndicator(ingredient));
                        }
                    }
                }
            }
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            Texture2D texture;
            switch (_config.Type)
            {
                case WorkshopType.Cooper:
                    texture = Art.Cooper;
                    break;
                case WorkshopType.Well:
                    texture = Art.Well;
                    break;
                case WorkshopType.Smith:
                    texture = Art.Smith;
                    break;
                case WorkshopType.Carpenter:
                    texture = Art.Carpenter;
                    break;
                case WorkshopType.Market:
                    texture = Art.Market;
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Unknown workshop type");
            }
            Draw(spriteBatch, texture);

            Vector2 screenPosition = new Vector2(SquareX, SquareY) * Constants.TileSize;

            // Draw required ingredient indicators
            var numIndicators = _requiredIngredientIndicators.Count;
            var totalIndicatorWidth = numIndicators * RequiredIngredientIndicator.Width;

            var margin = (Constants.TileSize * Width - totalIndicatorWidth) / (numIndicators + 1);

            for (int i = 0; i < _requiredIngredientIndicators.Count; i++) {
                var indicator = _requiredIngredientIndicators[i];
                var position = screenPosition + new Vector2(
                    margin * (i + 1) + RequiredIngredientIndicator.Width * i,
                    - RequiredIngredientIndicator.Height / 2
                );
                indicator.Draw(gameTime, spriteBatch, position);
            }

            // Draw progress bar
            if (orders.Count > 0)
            {
                var order = orders.Peek();
                var percentage = order.PercentageComplete(gameTime);

                _progressBar.Draw(spriteBatch, percentage);
            }

            // if (orders.Count == 0) 
            // {
            //     for (int i = 0; i < _config.Ingredients.Length; i++)
            //     {
            //         Item ingredient = _config.Ingredients[i];
            //
            //         // Check the storage value; if 0, draw the icon
            //         if (storage.ContainsKey(ingredient) && storage[ingredient] == 0)
            //         {
            //             // Calculate position for this icon
            //             centeredTopOfWorkshopShifted += new Vector2(itemIconSize*i, 0);
            //             // Draw the ingredient icon (using your existing ItemDrawer)
            //             ItemDrawer.Draw(spriteBatch, ingredient, centeredTopOfWorkshopShifted);
            //         }
            //     }
            // }
            //
            // // Show Crafting Progress
            // Vector2 progressBarPosition = centeredTopOfWorkshopShifted + new Vector2(itemIconSize/2, -itemIconSize/2);
            // if (orders.Count > 0)
            // {
            //     Order order = orders.Peek();
            //     float percentage = order.PercentageComplete(gameTime);
            //
            //     //progress pie chart, made from pregenerated pie charts
            //     int index = (int)(MathHelper.Clamp(percentage, 0f, 1f) * 10);
            //     spriteBatch.Draw(
            //         Art.PieTextures[index, orders.Peek().team.TeamNumber],
            //         progressBarPosition,
            //         Color.White
            //     );  
            // }
            //
            // // Draw ready item
            // Vector2 readyItemPosition = progressBarPosition + new Vector2(itemIconSize, itemIconSize / 2);
            // if (readyItems.Count > 0)
            // {
            //     ItemDrawer.Draw(
            //         spriteBatch,
            //         _config.Output,
            //         readyItemPosition
            //     );
            //
            //     // Instead of drawing team number text, draw a border around the output item.
            //     // Decide on a border color based on team. For example, if TeamNumber 1 = white, otherwise black.
            //     Color borderColor = (readyItems.Peek().TeamNumber == 1) ? Color.White : Color.Black;
            //
            //     // Calculate the top-left corner of the image
            //     Vector2 topLeft = readyItemPosition - new Vector2(itemIconSize / 2f, itemIconSize / 2f);
            //
            //     // Use a smaller border thickness
            //     int borderThickness = 2;
            //
            //     // Create a rectangle that exactly matches the image, then shrink it a bit so the border draws inside
            //     Rectangle borderRect = new Rectangle(
            //         (int)topLeft.X,
            //         (int)topLeft.Y,
            //         itemIconSize,
            //         itemIconSize
            //     );
            //     // Shrink the rectangle by 2 pixels total (1 on each side)
            //     borderRect.Inflate(0, 0);
            //
            //
            //
            //     // Draw top border
            //     spriteBatch.Draw(Art.Pixel, new Rectangle(borderRect.X, borderRect.Y, borderRect.Width, borderThickness), borderColor);
            //     // Draw left border
            //     spriteBatch.Draw(Art.Pixel, new Rectangle(borderRect.X, borderRect.Y, borderThickness, borderRect.Height), borderColor);
            //     // Draw bottom border
            //     spriteBatch.Draw(Art.Pixel, new Rectangle(borderRect.X, borderRect.Y + borderRect.Height - borderThickness, borderRect.Width, borderThickness), borderColor);
            //     // Draw right border
            //     spriteBatch.Draw(Art.Pixel, new Rectangle(borderRect.X + borderRect.Width - borderThickness, borderRect.Y, borderThickness, borderRect.Height), borderColor);
            //
            // }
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

            // Check if item is currently required
            if (!_currentRequiredIngredients.Contains(item))
            {
                return false;
            }
            
            // Workshop can store the item
            _currentRequiredIngredients.Remove(item); // Only removes the first instance of the item

            // Remove item from indicator list
            _requiredIngredientIndicators.Remove(
                _requiredIngredientIndicators.Find(
                    indicator => indicator.Item == item
                )
            );

            // Check if the workshop has all the ingredients to start crafting
            if (_currentRequiredIngredients.Count == 0)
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
