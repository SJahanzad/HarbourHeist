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
        public static SpriteSheet DarkPirate { get; private set;}
        public static SpriteSheet LightPirate { get; private set;}

        // NPC textures
        public static Texture2D NPC { get; private set; }

        // Item textures
        public static Texture2D ItemWood { get; private set; }
        public static Texture2D ItemIron { get; private set; }
        public static Texture2D ItemEmptyBarrel { get; private set; }
        public static Texture2D ItemPegLeg { get; private set; }
        public static Texture2D ItemWeapon { get; private set; }
        public static Texture2D ItemFilledBarrel { get; private set; }
        public static Texture2D ItemCompass { get; private set; }

        // Inventory textures
        public static Texture2D Selected { get; private set; }
        public static Texture2D Unselected { get; private set; }

        // Building textures
        public static Texture2D Forest { get; private set; }
        public static Texture2D Mine { get; private set; }
        public static Texture2D Path { get; private set; }
        public static Texture2D Cooper { get; private set; }
        public static Texture2D Well { get; private set; }
        public static Texture2D Smith { get; private set; }
        public static Texture2D Carpenter { get; private set; }
        public static Texture2D Market { get; private set; }

        //Workshop Progress 
        public static Texture2D Pixel; //Progress Bar
        public static Texture2D[,] PieTextures; // Progress Pie Chart
        public static Texture2D RequiredIngredientIndicator { get; private set; }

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
            Texture2D texture = content.Load<Texture2D>("Art/Pirate/Dark");
            Texture2DAtlas atlas = Texture2DAtlas.Create("Atlas/DarkPirate", texture, 32, 32);
            DarkPirate = new SpriteSheet("SpriteSheet/DarkPirate", atlas);
            DarkPirate.DefineAnimation("idle", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(0.4));
            });
            DarkPirate.DefineAnimation("walk", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 2, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 3, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 4, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 5, duration: TimeSpan.FromSeconds(0.2));
            });
            //Light Pirate
            texture = content.Load<Texture2D>("Art/Pirate/Light");
            atlas = Texture2DAtlas.Create("Atlas/LightPirate", texture, 32, 32);
            LightPirate = new SpriteSheet("SpriteSheet/LightPirate", atlas);
            LightPirate.DefineAnimation("idle", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(0.4));
            });
            LightPirate.DefineAnimation("walk", builder =>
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
                (int) ConfigurationManager.GetConfig().NPC.HitboxRadius,
                Color.LightCoral
            );

            // Item textures
            ItemWood = content.Load<Texture2D>("Art/Items/Wood");
            ItemIron = content.Load<Texture2D>("Art/Items/Iron");
            ItemEmptyBarrel = content.Load<Texture2D>("Art/Items/EmptyBarrel");
            ItemFilledBarrel = content.Load<Texture2D>("Art/Items/FilledBarrel");
            ItemWeapon = content.Load<Texture2D>("Art/Items/Weapon");
            ItemPegLeg = content.Load<Texture2D>("Art/Items/PegLeg");
            ItemCompass = content.Load<Texture2D>("Art/Items/Compass");

            // Inventory textures
            Selected = content.Load<Texture2D>("Art/Items/Selected");
            Unselected = content.Load<Texture2D>("Art/Items/Unselected");

            // Building textures
            Forest = content.Load<Texture2D>("Art/Buildings/Forest");
            Mine = content.Load<Texture2D>("Art/Buildings/Mine");
            Well = content.Load<Texture2D>("Art/Buildings/Well");
            Cooper = content.Load<Texture2D>("Art/Buildings/Cooper");
            Smith = content.Load<Texture2D>("Art/Buildings/Smith");
            Carpenter = content.Load<Texture2D>("Art/Buildings/Carpenter");
            Market = content.Load<Texture2D>("Art/Buildings/Market");

            // Used for Progress Bar
            Pixel = new Texture2D(game.GraphicsDevice, 1, 1);
            Pixel.SetData(new[] { Color.White });

            // Used for Progress Pie Charts
            PieTextures = new Texture2D[11,2];
            for (int i = 0; i <= 10; i++) {
                PieTextures[i,0] = content.Load<Texture2D>($"Art/pieCharts/black_pie_{i * 10}");
                PieTextures[i,1] = content.Load<Texture2D>($"Art/pieCharts/white_pie_{i * 10}");
            } 

            // Required Item Indicator
            RequiredIngredientIndicator = content.Load<Texture2D>("Art/Buildings/RequiredIngredientIndicator");

            // Ships
            ShipDark = content.Load<Texture2D>("Art/Ship/ShipDark");
            ShipLight = content.Load<Texture2D>("Art/Ship/ShipLight");
            LobbyShipDark = content.Load<Texture2D>("Art/Ship/LobbyShipDark");
            LobbyShipLight = content.Load<Texture2D>("Art/Ship/LobbyShipLight");

            // Power-up textures
            PowerUpToCollect = content.Load<Texture2D>("Art/PowerUps/Powerup");
            PowerUpSpeed = content.Load<Texture2D>("Art/PowerUps/Speed");
            PowerUpInventoryUnion = content.Load<Texture2D>("Art/PowerUps/Union");

            // Fonts
            Font = content.Load<SpriteFont>("Font/Font");
        }
    }
}
