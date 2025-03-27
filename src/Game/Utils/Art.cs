using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    /**
     * Class to load all the textures used throughout the game.
     * Helps avoid loading the same texture multiple times.
     * Do not load textures elsewhere unless absolutely necessary.
     */
    public class Art
    {
        // Player textures
        public static SpriteSheet darkPirate { get; private set;}
        public static SpriteSheet lightPirate { get; private set;}

        // NPC textures
        public static Texture2D NPC { get; private set; }

        // Item textures
        public static Texture2D ItemWood { get; private set; }
        public static Texture2D ItemIron { get; private set; }
        public static Texture2D ItemBarrel { get; private set; }

        // Inventory textures
        public static Texture2D ItemSelected { get; private set; }
        public static Texture2D InventoryBackgroundSelected { get; private set; }
        public static Texture2D InventoryBackgroundUnselected { get; private set; }

        // Tile textures
        public static Texture2D Pier { get; private set; }
        public static Texture2D Water { get; private set; }

        // Building textures
        public static Texture2D Lumberjack { get; private set; }
        public static Texture2D Mine { get; private set; }
        public static Texture2D Path { get; private set; }
        public static Texture2D Cooper { get; private set; }

        //Workshop Progress 
        public static Texture2D Pixel; //Progress Bar
        public static Texture2D[] PieTextures; // Progress Pie Chart

        //Ship texture
        public static Texture2D ShipDark { get; private set; }
        public static Texture2D ShipLight { get; private set; }
        public static Texture2D LobbyShipDark { get; private set; }
        public static Texture2D LobbyShipLight { get; private set; }

        // Power-up textures
        public static Texture2D PowerUpToCollect { get; private set; }
        public static Texture2D PowerUpSpeed { get; private set; }
        public static Texture2D PowerUpInventoryUnion { get; private set; }

        // Fonts
        public static SpriteFont Font { get; private set; }

        public static void ApplyShader(Effect shader)
        {
            shader.CurrentTechnique.Passes[0].Apply();
        }


        public static void LoadContent(GameLabGame game, ContentManager content)
        {
            // Player textures
            // Dark Pirate
            Texture2D texture = content.Load<Texture2D>("Art/Pirate/darkpirate");
            Texture2DAtlas atlas = Texture2DAtlas.Create("Atlas/darkpirate", texture, 32, 32);
            darkPirate = new SpriteSheet("SpriteSheet/darkpirate", atlas);
            darkPirate.DefineAnimation("idle", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(0.4));
            });
            darkPirate.DefineAnimation("walk", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 2, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 3, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 4, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 5, duration: TimeSpan.FromSeconds(0.2));
            });
            //Light Pirate
            texture = content.Load<Texture2D>("Art/Pirate/lightpirate");
            atlas = Texture2DAtlas.Create("Atlas/lightpirate", texture, 32, 32);
            lightPirate = new SpriteSheet("SpriteSheet/lightpirate", atlas);
            lightPirate.DefineAnimation("idle", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(0.4));
            });
            lightPirate.DefineAnimation("walk", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 2, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 3, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 4, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 5, duration: TimeSpan.FromSeconds(0.2));
            });

            // NPC textures
            NPC = Utils.CreateCircleTexture(
                game.GraphicsDevice,
                ConfigurationManager.GetConfig().NPC.HitboxRadius,
                Color.LightCoral
            );

            // Item textures
            ItemWood = content.Load<Texture2D>("Art/Items/item_wood");
            ItemIron = content.Load<Texture2D>("Art/Items/item_iron");
            ItemBarrel = content.Load<Texture2D>("Art/Items/item_barrel");

            // Inventory textures
            ItemSelected = Utils.CreateRectangleTexture(
                game.GraphicsDevice,
                new Color(0, 0, 0, 50)
            );

            InventoryBackgroundSelected = content.Load<Texture2D>("Art/Items/inventory_slot");
            InventoryBackgroundUnselected = content.Load<Texture2D>("Art/Items/inventory_slot_unselected");

            // Building textures
            Lumberjack = content.Load<Texture2D>("Art/Buildings/building_lumberjack");
            Mine = content.Load<Texture2D>("Art/Buildings/building_mine");

            // Used for Progress Bar
            Pixel = new Texture2D(game.GraphicsDevice, 1, 1);
            Pixel.SetData(new[] { Color.White });

            // Used for Progress Pie Charts
            PieTextures = new Texture2D[11];
            for (int i = 0; i <= 10; i++) {
                PieTextures[i] = content.Load<Texture2D>($"Art/pieCharts/pie_{i * 10}");
            } 

            Cooper = content.Load<Texture2D>("Art/Buildings/building_cooper");

            // Ships
            ShipDark = content.Load<Texture2D>("Art/Ship/ShipDark");
            ShipLight = content.Load<Texture2D>("Art/Ship/ShipLight");
            LobbyShipDark = content.Load<Texture2D>("Art/Ship/LobbyShipDark");
            LobbyShipLight = content.Load<Texture2D>("Art/Ship/LobbyShipLight");

            // Power-up textures
            PowerUpToCollect = content.Load<Texture2D>("Art/PowerUps/powerup");
            PowerUpSpeed = content.Load<Texture2D>("Art/PowerUps/speed");
            PowerUpInventoryUnion = content.Load<Texture2D>("Art/PowerUps/inventory_union");

            // Fonts
            Font = content.Load<SpriteFont>("Font/Font");
        }
    }
}
