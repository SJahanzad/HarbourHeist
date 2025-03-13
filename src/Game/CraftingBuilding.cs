using System.Collections.Generic;

namespace GameLab
{
    abstract public class CraftingBuilding : InteractiveBuilding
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

        protected CraftingBuilding(
            GameLabGame game,
            int squareX,
            int squareY,
            int width,
            int height
        ) : base(game, squareX, squareY, width, height)
        {
        }
    }
}
