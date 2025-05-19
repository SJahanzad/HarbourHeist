using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ItemSourceBuilding : InteractiveBuilding
    {
        public Item Item { get; }
        private ItemFlag ItemFlag { get; set; }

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
            ItemFlag = new ItemFlag(Item, Art.PickUpFlag);
        }

        
        public override void Update(GameTime gameTime)
        {
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch, bool drawFlags = true)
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
            if(drawFlags) DrawPickupFlag(spriteBatch, gameTime);
        }

        public void DrawPickupFlag(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            // Draw Pickup flag
            Vector2 screenPosition = new Vector2(SquareX, SquareY) * Constants.TileSize;
            var margin = (Constants.TileSize * Width - ItemFlag.Width) /2;
            var position = screenPosition + new Vector2(
                    margin,
                    - ItemFlag.Height * 0.75f
            );
            ItemFlag.Draw(gameTime, spriteBatch, position);
        }
    }
}
