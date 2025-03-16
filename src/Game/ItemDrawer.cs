using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ItemDrawer
    {
        private static Dictionary<Item, Texture2D> _textures = new Dictionary<Item, Texture2D>();
        private static Texture2D _selectedTexture;

        public static int ITEM_ICON_HEIGHT { get; set; }
        
        /**
         * Draw an item
         */
        public static void Draw(SpriteBatchWrapper spriteBatch, Item item, Vector2 position, bool selected)
        {
            if (selected)
            {
                spriteBatch.Draw(
                    Art.ItemSelected, 
                    new Rectangle(
                        (int) position.X - ITEM_ICON_HEIGHT / 2,
                        (int) position.Y - ITEM_ICON_HEIGHT / 2,
                       ITEM_ICON_HEIGHT,
                       ITEM_ICON_HEIGHT
                    ),
                    Color.White
                );
            }

            Texture2D texture = null;
            switch (item)
            {
                case Item.Wood:
                    texture = Art.ItemWood;
                    break;
                case Item.Iron:
                    texture = Art.ItemIron;
                    break;
                case Item.Barrel:
                    texture = Art.ItemBarrel;
                    break;
                case Item.None:
                    break;
                default:
                    throw new ArgumentOutOfRangeException("No texture found for item type");
            }

            if (texture != null)
            {
                spriteBatch.Draw(
                    texture, 
                    new Rectangle(
                        (int) position.X - ITEM_ICON_HEIGHT / 2,
                        (int) position.Y - ITEM_ICON_HEIGHT / 2,
                        ITEM_ICON_HEIGHT,
                        ITEM_ICON_HEIGHT
                    ),
                    Color.White
                );
            }
        }
    }
}
