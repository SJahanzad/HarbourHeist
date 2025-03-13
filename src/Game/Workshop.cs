using System.Collections.Generic;

namespace GameLab
{
    abstract public class Workshop : InteractiveBuilding
    {
        // The item that the building can craft
        private Item output;

        // List of ingredients needed to craft the output
        private readonly Item[] ingredients;

        // How many of each ingredient is stored in the building
        private int[] storage;

        // The maximum amount of each ingredient that can be stored in the building
        private int storageLimit;

        // Queue of items ready for pickup 
        private Queue<Team> readyItems;

        protected Workshop(
            GameLabGame game,
            int squareX,
            int squareY,
            WorkshopConfigManager.WorkshopConfig config
        ) : base(game, squareX, squareY, config.Width, config.Height)
        {
        }
    }
}
