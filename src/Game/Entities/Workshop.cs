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

        // UI elements
        private WorkshopProgressBar _progressBar;
        private List<ItemFlag> _requiredIngredientIndicators;
        private ItemReadyIndicator _itemReadyIndicator;
        private ItemFlag _outputIndicator;

        // Queue of items ready for pickup 
        private Team? _readyItem;

        // The configuration of the workshop
        private WorkshopConfig _config;

        // Queue of orders
        private Queue<Order> orders;

        public override bool Solid => base.Solid;

        public Workshop(
            GameLabGame game,
            int squareX,
            int squareY,
            int width,
            int height,
            WorkshopConfig config,
            MapManager mapManager = null
        ) : base(game, squareX, squareY, width, height)
        {
            _config = config;

            _currentRequiredIngredients = new List<Item>();
            _requiredIngredientIndicators = new List<ItemFlag>();
            _outputIndicator = new ItemFlag(config.Output, Art.PickUpFlag);

            foreach (Item ingredient in _config.Ingredients)
            {
                _currentRequiredIngredients.Add(ingredient);
                _requiredIngredientIndicators.Add(new ItemFlag(ingredient, Art.DropOffFlag));
            }
            
            _readyItem = null;
            orders = new Queue<Order>();

            // UI elements
            var buildingWidth = Constants.TileSize * Width;
            var progressBarConfig = ConfigurationManager.GetConfig().UI.WorkshopProgressBar;
            var margin = new Vector2(0, - (progressBarConfig.Height + progressBarConfig.MarginBottom));

            _progressBar = new WorkshopProgressBar(
                new Vector2(squareX, squareY) * Constants.TileSize + margin,
                buildingWidth,
                Art.ProgressBarColor
            );

            _itemReadyIndicator = new ItemReadyIndicator(game, this);

            if (mapManager != null) {
                if (!mapManager.WorkshopLocations.ContainsKey(_config.Type)) {
                    mapManager.WorkshopLocations[_config.Type] = new List<Vector2>();
                }
                mapManager.WorkshopLocations[_config.Type].Add(new Vector2(squareX, squareY));
            }
        }

        public override void Update(GameTime gameTime)
        {
            // Process orders
            if (orders.Count > 0)
            {
                Order order = orders.Peek();
                if (!order.Started(gameTime))
                {
                    order.Start(gameTime);
                }

                // Check if order is done
                if (order.Complete(gameTime))
                {
                    // Replace any previously finished item with the new one
                    _readyItem = order.team;
                    orders.Dequeue();

                    CraftingCompleteSound(_config.Output);

                    if (orders.Count == 0)
                    {
                        // Reset required ingredients
                        foreach (Item ingredient in _config.Ingredients)
                        {
                            _currentRequiredIngredients.Add(ingredient);
                            _requiredIngredientIndicators.Add(new ItemFlag(ingredient, Art.DropOffFlag));
                        }
                    }
                }
            }
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch, bool drawFlags = true)
        {
            // Draw item ready indicator
            if (_readyItem != null)
            {
                _itemReadyIndicator.Draw(gameTime, spriteBatch, _readyItem);
            }

            // Draw building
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
                case WorkshopType.AnchorSmith:
                    texture = Art.AnchorSmith;
                    break;
                case WorkshopType.FishingShop:
                    texture = Art.FishingShop;
                    break;
                case WorkshopType.Brewery:
                    texture = Art.Brewery;
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Unknown workshop type");
            }
            base.Draw(spriteBatch, texture);

            Vector2 screenPosition = new Vector2(SquareX, SquareY) * Constants.TileSize;

            // Draw required ingredient indicators
            var numIndicators = _requiredIngredientIndicators.Count + 1;
            var totalIndicatorWidth = numIndicators * ItemFlag.Width;

            var margin = Math.Max((Constants.TileSize * Width - totalIndicatorWidth) / (numIndicators + 1), 2);
            var allIndicatorsWidth = margin * (numIndicators + 1) + ItemFlag.Width * numIndicators;

            var buildingMiddleX = screenPosition.X + Constants.TileSize * Width / 2;

            for (int i = 0; i < numIndicators; i++) {
                var indicator = _outputIndicator;
                if (i < _requiredIngredientIndicators.Count)
                {
                    indicator = _requiredIngredientIndicators[i];
                }

                if (indicator == _outputIndicator && orders.Count != 0)
                {
                    // Don't draw the output indicator if there is an order in progress
                    continue;
                }

                var position = new Vector2(
                    buildingMiddleX - allIndicatorsWidth / 2 + margin * (i + 1) + ItemFlag.Width * i,
                    screenPosition.Y - ItemFlag.Height * 0.75f
                );
                if (drawFlags) indicator.Draw(gameTime, spriteBatch, position);
            }



            // Draw progress bar
            if (orders.Count > 0)
            {
                var order = orders.Peek();
                var percentage = order.PercentageComplete(gameTime);

                _progressBar.Draw(spriteBatch, percentage);
            }
        }

        /**
         * Drop off an item at the workshop.
         * 
         * @param player The player picking up the item
         * @return The item picked up, or null if no item is available
         */
        public int DropOff(GameTime gameTime, Player player, Item[] inventory)
        {   
            if (orders.Count > 0)
            {
                return -1;
            }
            for (int i = 0; i < inventory.Length; i++)  {
                Item item =  inventory[i];
                // Check if item is currently required
                if (_currentRequiredIngredients.Contains(item))
                {
                    AcceptItem(gameTime, player, item);
                    return i;
                }
            }
            return -1; 
        }

        public bool AcceptItemWildcard(GameTime gameTime, Player player)
        {   
            if (orders.Count > 0)
            {
                return false;
            }
            // pick random item that's still available
            Random random = new Random();
            int missingItems = _currentRequiredIngredients.Count;
            Item item = _currentRequiredIngredients[random.Next(0, missingItems)];

            AcceptItem(gameTime, player, item);

            return true;
        }

        public void AcceptItem(GameTime gameTime, Player player, Item item) {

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
            }

        }

        /**
         * Pick up an item from the workshop.
         * 
         * @param player The player picking up the item
         * @return The item picked up, or Item.None if no item is available
         */
        public Item PickUp(Player player)
        {
            // Check if the player is on the correct team
            if (_readyItem != player.Team)
            {
                return Item.None;
            }

            // Player is on the correct team
            _readyItem = null;
            return _config.Output;
        }

        public bool SwitchReadyItem(GameTime gameTime, Player player) {
            if (_readyItem != null)
            {
                _readyItem = player.Team;
                return true;
            }
            return false;
        }

        public void CraftingCompleteSound(Item item) {
            string name = "";
            switch (item) {
                case Item.EmptyBarrel:
                    name = "barrelCrafted";
                    break;
                case Item.Compass:
                    name = "compassCrafted";
                    break;
                case Item.PegLeg:
                    name = "pegLegCrafted";
                    break;
                case Item.Weapon:
                    name = "swordCrafted";
                    break;
                case Item.FilledBarrel:
                    name = "waterBarrelCrafted";
                    break;
                case Item.RumBarrel:
                    name = "rumBarrelCrafted";
                    break;
                case Item.FishingRod:
                    name = "fishingRodCrafted";
                    break;
                case Item.Anchor:
                    name = "anchorCrafted";
                    break;
                default:
                    name = "itemPickUp";
                    break;
            }
            SoundManager.PlaySound(name);
        }
    }
}
