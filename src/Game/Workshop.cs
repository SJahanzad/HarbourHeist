using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class Workshop : InteractiveBuilding
    {
        // How many of each ingredient is stored in the building
        private int[] storage;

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
            storage = new int[config.Ingredients.Length];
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
    }
}
