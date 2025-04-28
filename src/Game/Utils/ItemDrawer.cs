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
         * Draw an item
         * Note that this function's position input is the *center* of the drawn item
         */
        public static void Draw(SpriteBatchWrapper spriteBatch, Item item, Vector2 position)
        {            
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;

            Texture2D texture = null;
            switch (item)
            {
                case Item.Wood:
                    texture = Art.ItemWood;
                    break;
                case Item.Iron:
                    texture = Art.ItemIron;
                    break;
                case Item.EmptyBarrel:
                    texture = Art.ItemEmptyBarrel;
                    break;
                case Item.FilledBarrel:
                    texture = Art.ItemFilledBarrel;
                    break;
                case Item.Weapon:
                    texture = Art.ItemWeapon;
                    break;
                case Item.Compass:
                    texture = Art.ItemCompass;
                    break;
                case Item.PegLeg:
                    texture = Art.ItemPegLeg;
                    break;
                case Item.Rope:
                    texture = Art.ItemRope;
                    break;
                case Item.FishingRod:
                    texture = Art.ItemFishingRod;
                    break;
                case Item.Anchor:
                    texture = Art.ItemAnchor;
                    break;
                case Item.RumBarrel:
                    texture = Art.ItemRumBarrel;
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
                        (int) position.X - itemIconSize / 2,
                        (int) position.Y - itemIconSize / 2,
                        itemIconSize,
                        itemIconSize
                    ),
                    Color.White
                );
            }
        }
        // For inventories we additionally want a background
        public static void DrawForInventory(SpriteBatchWrapper spriteBatch, Item item, Vector2 position, bool selected)
        {            
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;

            var layer = LayerManager.GetPlayerInventoryLayer(position);

            // Draw the item background
            spriteBatch.Draw(
                selected ? Art.Selected : Art.Unselected, 
                new Rectangle(
                    (int) position.X - itemIconSize / 2,
                    (int) position.Y - itemIconSize / 2,
                    itemIconSize,
                    itemIconSize
                ),
                Color.White,
                layer: layer
            );

            Texture2D texture = null;
            switch (item)
            {
                case Item.Wood:
                    texture = Art.ItemWood;
                    break;
                case Item.Iron:
                    texture = Art.ItemIron;
                    break;
                case Item.EmptyBarrel:
                    texture = Art.ItemEmptyBarrel;
                    break;
                case Item.FilledBarrel:
                    texture = Art.ItemFilledBarrel;
                    break;
                case Item.Weapon:
                    texture = Art.ItemWeapon;
                    break;
                case Item.Compass:
                    texture = Art.ItemCompass;
                    break;
                case Item.PegLeg:
                    texture = Art.ItemPegLeg;
                    break;
                case Item.Rope:
                    texture = Art.ItemRope;
                    break;
                case Item.FishingRod:
                    texture = Art.ItemFishingRod;
                    break;
                case Item.Anchor:
                    texture = Art.ItemAnchor;
                    break;
                case Item.RumBarrel:
                    texture = Art.ItemRumBarrel;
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
                        (int) position.X - itemIconSize / 2,
                        (int) position.Y - itemIconSize / 2,
                        itemIconSize,
                        itemIconSize
                    ),
                    Color.White,
                    layer: layer + 0.001f
                );
            }
        }

        public static void DrawForPowerUp(
            SpriteBatchWrapper spriteBatch,
            PowerUp? powerUp,
            Vector2 position,
            float percent,
            float backgroundLayer
        )
        {            
            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;

            // Draw the item background
            spriteBatch.Draw(
                Art.PowerUpBackground, 
                new Rectangle(
                    (int) position.X,
                    (int) position.Y,
                    itemIconSize,
                    itemIconSize
                ),
                Color.White,
                layer: backgroundLayer
            );

            Texture2D texture = null;
            switch (powerUp)
            {
                case PowerUp.Speed:
                    texture = Art.PowerUpSpeed;
                    break;
                case PowerUp.InventoryUnion:
                    texture = Art.PowerUpInventoryUnion;
                    break;
                case PowerUp.ItemDestroy:
                    texture = Art.PowerUpItemDestroy;
                    break;
                case PowerUp.ItemWildcard:
                    texture = Art.PowerUpItemWildcard;
                    break;
                case PowerUp.StealReadyItem:
                    texture = Art.PowerUpStealReadyItem;
                    break;
                case PowerUp.Brawl:
                    texture = Art.PowerUpBrawler;
                    break;
                case PowerUp.Stealing:
                    texture = Art.PowerUpStealing;
                    break;
                default:
                    //No powerups currently
                    texture = null;
                    break;
            }

            if (texture != null)
            {
                spriteBatch.DrawPartialOverlaid(
                    texture, 
                    new Rectangle(
                        (int) position.X,
                        (int) position.Y,
                        itemIconSize,
                        itemIconSize
                    ),
                    Color.White,
                    percent,
                    layer: backgroundLayer + 0.001f
                );
            }
        }
    }
}
