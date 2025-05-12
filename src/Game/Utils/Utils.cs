using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;
using Newtonsoft.Json.Linq;
using Physics = nkast.Aether.Physics2D.Common;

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
         * Create border circle texture.
         */
        public static Texture2D CreateBorderEllipseTexture(
            GraphicsDevice graphics,
            int width,
            int height,
            Color color
        )
        {
            Texture2D texture = new Texture2D(graphics, width, height);

            Color[] data = new Color[width * height];

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = Color.Transparent;
            }

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    var y = i - height / 2;
                    var x = j - width / 2;

                    var distanceSquared = Math.Pow(x, 2) / Math.Pow(width / 2, 2) + Math.Pow(y, 2) / Math.Pow(height / 2, 2);

                    if (distanceSquared < 1)
                    {
                        var opacity = Math.Min(Math.Pow(distanceSquared + 0.15, 3), 1);

                        var currColor = new Color(
                            (byte)(color.R * opacity),
                            (byte)(color.G * opacity),
                            (byte)(color.B * opacity),
                            (byte)(opacity * 255)
                        );
                        data[i * width + j] = currColor;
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
            switch (item)
            {
                case Item.Wood:
                    return Art.ItemWood;
                case Item.Iron:
                    return Art.ItemIron;
                case Item.EmptyBarrel:
                    return Art.ItemEmptyBarrel;
                case Item.FilledBarrel:
                    return Art.ItemFilledBarrel;
                case Item.Weapon:
                    return Art.ItemWeapon;
                case Item.Compass:
                    return Art.ItemCompass;
                case Item.PegLeg:
                    return Art.ItemPegLeg;
                case Item.Rope:
                    return Art.ItemRope;
                case Item.FishingRod:
                    return Art.ItemFishingRod;
                case Item.Anchor:
                    return Art.ItemAnchor;
                case Item.RumBarrel:
                    return Art.ItemRumBarrel;
                default:
                    throw new ArgumentOutOfRangeException("No texture found for item type");
            }
        }

        public static Texture2D GetPowerUpTexture(PowerUp powerUp)
        {
            switch (powerUp)
            {
                case PowerUp.Speed:
                    return Art.PowerUpSpeed;
                case PowerUp.InventoryUnion:
                    return Art.PowerUpInventoryUnion;
                case PowerUp.ItemDestroy:
                    return Art.PowerUpItemDestroy;
                case PowerUp.ItemWildcard:
                    return Art.PowerUpItemWildcard;
                case PowerUp.StealReadyItem:
                    return Art.PowerUpStealReadyItem;
                case PowerUp.Brawl:
                    return Art.PowerUpBrawler;
                case PowerUp.Stealing:
                    return Art.PowerUpStealing;
                default:
                    throw new NotImplementedException();
            }
        }

        /*
         * Helper function to parse the user-defined option values from strings to JsonElements
         * which are later saved to configuration file (config.json)
         */
        public static Dictionary<string, JToken> GetParsedJsonDict(ref Dictionary<string, object> dict_in)
        {
            Dictionary<string, JToken> dict_out = new();

            foreach (var kvp in dict_in)
            {
                string thing = kvp.Value.ToString();
                dict_out[kvp.Key] = JToken.Parse(kvp.Value.ToString());
            }

            return dict_out;
        }

        public static void DrawLine(
            SpriteBatchWrapper spriteBatch,
            Vector2 start,
            Vector2 end,
            int thickness,
            Color color
        )
        {
            var d = (int) Vector2.Distance(start, end);
            var texture = new Texture2D(spriteBatch.GraphicsDevice, d, thickness);

            var data = new Color[d * thickness];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = color;
            }
            texture.SetData(data);

            var angle = (float) Math.Atan2(end.Y - start.Y, end.X - start.X);
            var origin = new Vector2(0, thickness / 2);

            spriteBatch.Draw(
                texture,
                start,
                Color.White,
                rotation: angle,
                origin: origin,
                scale: 1.0f
            );
        }

        public static float Map(float value, float from1, float to1, float from2, float to2)
        {
            return (value - from1) / (to1 - from1) * (to2 - from2) + from2;
        } 

        public static Physics.Vector2 ToPhysicsVector(Vector2 vector)
        {
            return new Physics.Vector2(vector.X, vector.Y);
        }

        public static Vector2 ToVector2(Physics.Vector2 vector)
        {
            return new Vector2(vector.X, vector.Y);
        }

        public static Vector2 Limit(Vector2 vector, float max)
        {
            if (vector.Length() > max)
            {
                return Vector2.Normalize(vector) * max;
            }
            return vector;
        }

        public static Vector2 SetMagnitude(Vector2 vector, float magnitude)
        {
            if (vector.Length() > 0)
            {
                return Vector2.Normalize(vector) * magnitude;
            }
            return vector;
        }

        public static Dictionary<Item, int> GenerateRandomOrderList()
        {
            // pull all the keys from the config OrderList and parse them into Item enums
            var allItems = ConfigurationManager
                                .GetConfig()
                                .OrderList
                                .Keys
                                .Select(name => Enum.Parse<Item>(name));
            return GenerateRandomOrderList(allItems);
        }

        public static Dictionary<Item, int> GenerateRandomOrderList(IEnumerable<Item> allowedItems)
        {
            // convert to list of names for random selection
            var itemNames = allowedItems
                                .Select(i => i.ToString())
                                .ToList();
            var result = new Dictionary<Item, int>();

            int minTotal    = 9;
            int maxTotal    = 11;
            int minPerItem  = 0;
            int maxPerItem  = 3;
            var random      = new Random();

            // start with one of each allowed item
            foreach (var name in itemNames)
            {
                var item = (Item)Enum.Parse(typeof(Item), name);
                result[item] = minPerItem;
            }

            int total = result.Values.Sum();

            // add random extra items until we hit maxTotal (with occasional early exit)
            while (total < maxTotal)
            {
                var name = itemNames[random.Next(itemNames.Count)];
                var item = (Item)Enum.Parse(typeof(Item), name);

                if (result[item] < maxPerItem)
                {
                    result[item]++;
                    total++;
                }

                // if we've passed minTotal, 20% chance to break early
                if (total >= minTotal && random.NextDouble() < 0.2)
                    break;
            }

            return result;
        }

        public static SpriteSheet GetRandomNPCSpriteSheet()
        {
            var spriteSheet = Art.NPCPirate[0];
            // var spriteSheet = Art.NPCPirate[new Random().Next(Art.NPCPirate.Length)];
            return spriteSheet;
        }

        public static void SetAnimationImmediate(AnimatedSprite animatedSprite, string animationName, GameTime gameTime)
        {
            animatedSprite.SetAnimation(animationName);
            animatedSprite.Controller.Speed = 100;
            animatedSprite.Update(gameTime);
            animatedSprite.Controller.Speed = 1;
        }

        public static bool IsMiddleUIButtonSelected(GameLabGame game)
        {
            foreach (var player in game.Players)
            {
                var local     = player;
                Vector2 world = local.Position;

                var mapArray  = game.Map;
                float ts      = Constants.TileSize;
                float wWorld  = mapArray.GetLength(1) * ts;

                Vector2 trigCenter = new Vector2(wWorld * 0.50f, ts);

                const float radius = 64f;
                float dC = Vector2.Distance(world, trigCenter);

                if (dC <= radius) return true;
            }

            return false;
        }

        public static Dictionary<Item, int> ConvertToEnumDictionary(Dictionary<string, int> input)
        {
            var result = new Dictionary<Item, int>();

            foreach (var kvp in input)
            {
                if (Enum.TryParse(kvp.Key, out Item item))
                {
                    result[item] = kvp.Value;
                }
            }
            return result;
        }
    }
}
