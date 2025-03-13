using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ItemDrawer
    {
        private static Dictionary<Item, Texture2D> _textures = new Dictionary<Item, Texture2D>();
        private static Texture2D _selectedTexture;

        private const int ITEM_ICON_HEIGHT = 32;
        
        /**
         * Load the textures for the items
         * Needs to be called in the GameLabGame.LoadContent method.
         */
        public static void LoadContent(GameLabGame game, ContentManager content)
        {
            foreach (Item item in Enum.GetValues(typeof(Item)))
            {
                switch (item)
                {
                    case Item.Wood:
                        _textures[item] = content.Load<Texture2D>("item_wood");
                        break;
                    case Item.Iron:
                        _textures[item] = content.Load<Texture2D>("iron");
                        break;
                    case Item.None:
                        // TODO: Remove once no longer necessary
                        _textures[item] = Utils.CreateCircleTexture(
                            game.GraphicsDevice,
                            ITEM_ICON_HEIGHT / 2,
                            Color.LightGray
                        );
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("No texture found for item type");
                }
            }

            _selectedTexture = Utils.CreateRectangleTexture(
                game.GraphicsDevice, 
                ITEM_ICON_HEIGHT,
                ITEM_ICON_HEIGHT,
                new Color(0, 0, 0, 100)
            );
        }

        /**
         * Draw an item
         */
        public static void Draw(SpriteBatchWrapper spriteBatch, Item item, Vector2 position, bool selected)
        {
            if (selected)
            {
                spriteBatch.Draw(
                    _selectedTexture, 
                    new Rectangle(
                        (int) position.X - ITEM_ICON_HEIGHT / 2,
                        (int) position.Y - ITEM_ICON_HEIGHT / 2,
                       ITEM_ICON_HEIGHT,
                       ITEM_ICON_HEIGHT
                    ),
                    Color.White
                );
            }

            spriteBatch.Draw(
                _textures[item], 
                new Rectangle(
                    (int) position.X - ITEM_ICON_HEIGHT / 2,
                    (int) position.Y - ITEM_ICON_HEIGHT / 2,
                    ITEM_ICON_HEIGHT,
                    ITEM_ICON_HEIGHT
                ),
                new Rectangle(0, 0, ITEM_ICON_HEIGHT, ITEM_ICON_HEIGHT),
                Color.White
            );
        }
    }
}
