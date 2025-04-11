using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ItemSourceBuilding : InteractiveBuilding
    {
        public Item Item { get; }

        public ItemSourceBuilding(
            GameLabGame game,
            int squareX,
            int squareY,
            int width,
            int height,
            Item item
        ) 
            : base(game, squareX, squareY, width, height)
        {
            Item = item;
        }

        
        public override void Update(GameTime gameTime)
        {
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            Texture2D texture = null;
            switch (Item)
            {
                case Item.Wood:
                    texture = Art.Forest;
                    break;
                case Item.Iron:
                    texture = Art.Mine;
                    break;
                case Item.Rope:
                    texture = Art.RopeMaker;
                    break;
                default:
                    throw new System.ArgumentOutOfRangeException(
                        "Cannot have item source building for item type " + Item
                    );
            }

            base.Draw(spriteBatch, texture);
        }
    }
}
