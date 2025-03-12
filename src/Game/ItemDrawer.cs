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

        private const int SELECTED_RECTANGLE_SIZE = 30;
        private const int ITEM_RADIUS = 10;
        
        /**
         * Load the textures for the items
         * Needs to be called in the GameLabGame.LoadContent method.
         */
        public static void LoadContent(GameLabGame game)
        {
            foreach (Item item in Enum.GetValues(typeof(Item)))
            {
                switch (item)
                {
                    case Item.Wood:
                        _textures[item] = Utils.CreateCircleTexture(
                            game.GraphicsDevice,
                            ITEM_RADIUS,
                            Color.Brown
                        );
                        break;
                    case Item.Iron:
                        _textures[item] = Utils.CreateCircleTexture(
                            game.GraphicsDevice,
                            ITEM_RADIUS,
                            Color.Gray
                        );
                        break;
                    case Item.None:
                        // TODO: Remove once no longer necessary
                        _textures[item] = Utils.CreateCircleTexture(
                            game.GraphicsDevice,
                            ITEM_RADIUS,
                            Color.LightGray
                        );
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("No texture found for item type");
                }
            }

            _selectedTexture = Utils.CreateRectangleTexture(
                game.GraphicsDevice, 
                SELECTED_RECTANGLE_SIZE,
                SELECTED_RECTANGLE_SIZE,
                Color.Black
            );
        }

        /**
         * Draw an item
         */
        public static void Draw(SpriteBatchWrapper spriteBatch, Item item, Vector2 position, bool selected)
        {
            spriteBatch.Draw(
                _textures[item], 
                new Vector2(
                    position.X - ITEM_RADIUS,
                    position.Y - ITEM_RADIUS
                ),
                Color.White
            );

            if (selected)
            {
                spriteBatch.Draw(
                    _selectedTexture, 
                    new Rectangle(
                        (int) position.X - SELECTED_RECTANGLE_SIZE / 2,
                        (int) position.Y - SELECTED_RECTANGLE_SIZE / 2,
                        SELECTED_RECTANGLE_SIZE,
                        SELECTED_RECTANGLE_SIZE
                    ),
                    Color.White
                );
            }
        }
    }
}
