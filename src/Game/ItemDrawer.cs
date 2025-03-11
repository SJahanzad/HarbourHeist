using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ItemDrawer
    {
        private static Dictionary<Item, Texture2D> _textures = new Dictionary<Item, Texture2D>();
        
        /**
         * Load the textures for the items
         * Needs to be called in the GameLabGame.LoadContent method.
         */
        public static void Initialize(GameLabGame game)
        {
            foreach (Item item in Enum.GetValues(typeof(Item)))
            {
                switch (item)
                {
                    case Item.Wood:
                        _textures[item] = Utils.CreateCircleTexture(game.GraphicsDevice, 10, Color.Brown);
                        break;
                    case Item.Iron:
                        _textures[item] = Utils.CreateCircleTexture(game.GraphicsDevice, 10, Color.Gray);
                        break;
                    case Item.None:
                        // TODO: Remove once no longer necessary
                        _textures[item] = Utils.CreateCircleTexture(game.GraphicsDevice, 10, Color.LightGray);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("No texture found for item type");
                }
            }
        }

        /**
         * Draw an item
         */
        public static void Draw(SpriteBatchWrapper spriteBatch, Item item, Vector2 position)
        {
            spriteBatch.Draw(_textures[item], position, Color.White);
        }
    }
}
