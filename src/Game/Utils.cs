using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class Utils
    {
        /**
         * Create the texture of a circle
         */
        public static Texture2D CreateCircleTexture(
            GraphicsDevice graphics, 
            int radius,
            Color color
        )
        {
            Texture2D texture = new Texture2D(graphics, radius * 2, radius * 2);

            Color[] data = new Color[(radius * 2) * (radius * 2)];

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = Color.Transparent;
            }

            for (int i = 0; i < radius * 2; i++)
            {
                for (int j = 0; j < radius * 2; j++)
                {
                    if (Math.Sqrt(Math.Pow(i - radius, 2) + Math.Pow(j - radius, 2)) < radius)
                    {
                        data[i * radius * 2 + j] = color;
                    }
                }
            }

            texture.SetData(data);

            return texture;
        }

        /**
         * Create the texture of a rectangle
         */
        public static Texture2D CreateRectangleTexture(
            GraphicsDevice graphics,
            Color color
        )
        {
            Texture2D texture = new Texture2D(graphics, 1, 1);
            texture.SetData(new[] { color });

            return texture;
        }

        public static Texture2D GetItemTexture(Item item)
        {
            switch(item)
            {
                case Item.Wood:
                    return Art.ItemWood;
                case Item.Iron:
                    return Art.ItemIron;
                case Item.Barrel:
                    return Art.ItemBarrel;
                default:
                    return Art.ItemSelected;
            }
        }

        public static Texture2D GetPowerUpTexture(PowerUp powerUp)
        {
            switch(powerUp)
            {
                case PowerUp.Speed:
                    return Art.PowerUpSpeed;
                case PowerUp.InventoryUnion:
                    return Art.PowerUpInventoryUnion;
                default:
                    throw new NotImplementedException();
            }
        }

        /*
         * Helper function to parse the user-defined option values from strings to JsonElements
         * which are later saved to configuration file (config.json)
         */
        public static Dictionary<string, JsonElement> getParsedJsonDict(ref Dictionary<string, object> dict_in)
        {
            Dictionary<string, JsonElement> dict_out = new();

            foreach (var kvp in dict_in)
            {
                string thing = kvp.Value.ToString();
                dict_out[kvp.Key] = JsonDocument.Parse(kvp.Value.ToString()).RootElement;
            }

            return dict_out;
        }
    }
}
