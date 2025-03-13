using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class Workshop : InteractiveBuilding
    {
        // How many of each ingredient is stored in the building
        private Dictionary<Item, int> storage;

        // Queue of items ready for pickup 
        private Queue<Team> readyItems;

        // The configuration of the workshop
        private WorkshopConfig _config;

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
        }

        public override void Update(GameTime gameTime)
        {
            throw new System.NotImplementedException();
        }

        public override void Draw(SpriteBatchWrapper spriteBatch)
        {
            switch (_config.Type)
            {
                case WorkshopType.Cooper:
                    Draw(spriteBatch, Art.Cooper);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Unknown workshop type");
            }
        }

        /**
         * Drop off an item at the workshop.
         * 
         * @param player The player picking up the item
         * @return The item picked up, or null if no item is available
         */
        public bool DropOff(Player player, Item item)
        {
            // Check if the workshop can store the item
            if (storage.ContainsKey(item) && storage[item] < _config.StorageLimit)
            {
                storage[item]++;
                return true;
            }

            return false;
        }
    }
}
