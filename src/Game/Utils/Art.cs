using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;
using Newtonsoft.Json;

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
        public static SpriteSheet DarkRunner { get; private set;}
        public static SpriteSheet LightPirate { get; private set;}
        public static SpriteSheet LightRunner { get; private set;}

        // NPC textures
        public static Texture2D NPC { get; private set; }

        // Item textures
        public static Texture2D ItemWood { get; private set; }
        public static Texture2D ItemIron { get; private set; }
        public static Texture2D ItemRope { get; private set; }
        public static Texture2D ItemEmptyBarrel { get; private set; }
        public static Texture2D ItemPegLeg { get; private set; }
        public static Texture2D ItemWeapon { get; private set; }
        public static Texture2D ItemFilledBarrel { get; private set; }
        public static Texture2D ItemCompass { get; private set; }
        public static Texture2D ItemFishingRod { get; private set; }
        public static Texture2D ItemAnchor { get; private set; }
        public static Texture2D ItemRumBarrel { get; private set; }

        // Inventory textures
        public static Texture2D Selected { get; private set; }
        public static Texture2D Unselected { get; private set; }

        // Building textures
        public static Texture2D Forest { get; private set; }
        public static Texture2D Mine { get; private set; }
        public static Texture2D RopeMaker { get; private set; }
        public static Texture2D Path { get; private set; }
        public static Texture2D Cooper { get; private set; }
        public static Texture2D Well { get; private set; }
        public static Texture2D Smith { get; private set; }
        public static Texture2D Carpenter { get; private set; }
        public static Texture2D Market { get; private set; }
        public static Texture2D FishingShop { get; private set; }
        public static Texture2D AnchorSmith { get; private set; }
        public static Texture2D Brewery { get; private set; }
        public static Texture2D Tutorial { get; private set; }
        public static Texture2D ChangingRoom { get; private set; }

        public static Texture2D UI { get; private set; }
        public static Texture2D Overlay { get; private set; }

        //Workshop Progress 
        public static Texture2D Pixel; //Progress Bar
        public static Texture2D[,] PieTextures; // Progress Pie Chart
        public static Texture2D RequiredIngredientIndicator { get; private set; }

        //Ship texture
        public static SpriteSheet ShipDark { get; private set; }
        public static SpriteSheet ShipLight { get; private set; }
        public static SpriteSheet LobbyShipDark { get; private set; }
        public static SpriteSheet LobbyShipLight { get; private set; }

        // Power-up textures
        public static Texture2D PowerUpToCollect { get; private set; }
        public static Texture2D PowerUpSpeed { get; private set; }
        public static Texture2D PowerUpInventoryUnion { get; private set; }
        public static Texture2D PowerUpBrawler { get; private set; }

        // Effect Animation
        public static SpriteSheet SpeedAnimation { get; private set; }
        public static SpriteSheet BubblesAnimation { get; private set; }
        public static SpriteSheet FishAnimation { get; private set; }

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
            DarkPirate = LoadPirateAnimation(content, "Dark");
            LightPirate = LoadPirateAnimation(content, "Light");
            DarkRunner = LoadPirateAnimation(content, "DarkRunner");
            LightRunner = LoadPirateAnimation(content, "LightRunner");


            // NPC textures
            NPC = Utils.CreateCircleTexture(
                game.GraphicsDevice,
                (int) ConfigurationManager.GetConfig().NPC.HitboxRadius,
                Color.LightCoral
            );

            // Item textures
            ItemWood = content.Load<Texture2D>("Art/Items/Wood");
            ItemIron = content.Load<Texture2D>("Art/Items/Iron");
            ItemRope = content.Load<Texture2D>("Art/Items/Rope");
            ItemEmptyBarrel = content.Load<Texture2D>("Art/Items/EmptyBarrel");
            ItemFilledBarrel = content.Load<Texture2D>("Art/Items/FilledBarrel");
            ItemWeapon = content.Load<Texture2D>("Art/Items/Weapon");
            ItemPegLeg = content.Load<Texture2D>("Art/Items/PegLeg");
            ItemCompass = content.Load<Texture2D>("Art/Items/Compass");
            ItemFishingRod = content.Load<Texture2D>("Art/Items/FishingRod");
            ItemAnchor = content.Load<Texture2D>("Art/Items/Anchor");
            ItemRumBarrel = content.Load<Texture2D>("Art/Items/RumBarrel");

            // Inventory textures
            Selected = content.Load<Texture2D>("Art/Items/Selected");
            Unselected = content.Load<Texture2D>("Art/Items/Unselected");

            // Building textures
            Forest = content.Load<Texture2D>("Art/Buildings/Forest");
            Mine = content.Load<Texture2D>("Art/Buildings/Mine");
            RopeMaker = content.Load<Texture2D>("Art/Buildings/RopeMaker");
            Well = content.Load<Texture2D>("Art/Buildings/Well");
            Cooper = content.Load<Texture2D>("Art/Buildings/Cooper");
            Smith = content.Load<Texture2D>("Art/Buildings/Smith");
            Carpenter = content.Load<Texture2D>("Art/Buildings/Carpenter");
            Market = content.Load<Texture2D>("Art/Buildings/Market");
            FishingShop = content.Load<Texture2D>("Art/Buildings/FishingShop");
            AnchorSmith = content.Load<Texture2D>("Art/Buildings/AnchorSmith");
            Brewery = content.Load<Texture2D>("Art/Buildings/Brewery");
            Tutorial = content.Load<Texture2D>("Art/Buildings/Tutorial");
            ChangingRoom = content.Load<Texture2D>("Art/Buildings/ChangingRoom");

            // UI
            UI = content.Load<Texture2D>("Art/UI/UI");
            Overlay = content.Load<Texture2D>("Art/UI/Overlay");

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
            ShipDark = LoadShipAnimation(content, "ShipDark");
            ShipLight = LoadShipAnimation(content, "ShipLight");
            LobbyShipDark = LoadShipAnimation(content, "LobbyShipDark");
            LobbyShipLight = LoadShipAnimation(content, "LobbyShipLight");

            // Power-up textures
            PowerUpToCollect = content.Load<Texture2D>("Art/PowerUps/Powerup");
            PowerUpSpeed = content.Load<Texture2D>("Art/PowerUps/Speed");
            PowerUpInventoryUnion = content.Load<Texture2D>("Art/PowerUps/Union");
            // PowerUpInventoryUnion = content.Load<Texture2D>("Art/PowerUps/Brawler");

            // Generic Animations
            var config = ConfigurationManager.GetConfig();
            SpeedAnimation = LoadGenericAnimation(content, "SpeedAnimation", 5, 0.2f);
            BubblesAnimation = LoadGenericAnimation(content, "Bubbles", 6, config.Animation.bubblesFrameDuration);
            FishAnimation = LoadGenericAnimation(content, "Fish", 4, config.Animation.fishFrameDuration);

            // Fonts
            Font = content.Load<SpriteFont>("Font/Font");
        }

        private static SpriteSheet LoadPirateAnimation(ContentManager content, string pirateName){
            Texture2D texture = content.Load<Texture2D>($"Art/Pirate/{pirateName}");
            Texture2DAtlas atlas = Texture2DAtlas.Create($"Atlas/{pirateName}", texture, 32, 32);
            SpriteSheet result = new SpriteSheet($"SpriteSheet/{pirateName}", atlas);
            result.DefineAnimation("idle", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(0.4));
            });
            result.DefineAnimation("walk", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 2, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 3, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 4, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 5, duration: TimeSpan.FromSeconds(0.2));
            });

            return result;
        }

        private static SpriteSheet LoadShipAnimation(ContentManager content, string name){
            Texture2D texture = content.Load<Texture2D>($"Art/Ship/{name}");
            Texture2DAtlas atlas = Texture2DAtlas.Create($"Atlas/Ship/{name}", texture, 64, 64);
            SpriteSheet result = new SpriteSheet($"SpriteSheet/Ship/{name}", atlas);
            result.DefineAnimation("idle", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 2, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 3, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 4, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 5, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 6, duration: TimeSpan.FromSeconds(0.4))
                    .AddFrame(regionIndex: 7, duration: TimeSpan.FromSeconds(0.4));
            });

            return result;
        }

        private static SpriteSheet LoadGenericAnimation(ContentManager content, string name, int steps, float frameTime)
        {
            Texture2D texture = content.Load<Texture2D>($"Art/Animations/{name}");
            Texture2DAtlas atlas = Texture2DAtlas.Create($"Atlas/Animations/{name}", texture, 32, 32);
            SpriteSheet result = new SpriteSheet($"SpriteSheet/Animations/{name}", atlas);
            result.DefineAnimation("default", builder =>
            {
                builder.IsLooping(true);
                for(int i = 0; i < steps; i++)
                {
                    builder.AddFrame(regionIndex: i, duration: TimeSpan.FromSeconds(frameTime));
                }                    
            });
            return result;
        }
    }
}
