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
        public static SpriteSheet DashedDarkPirate { get; private set;}
        public static SpriteSheet DarkRunner { get; private set;}
        public static SpriteSheet DashedDarkRunner { get; private set;}
        public static SpriteSheet LightPirate { get; private set;}
        public static SpriteSheet DashedLightPirate { get; private set;}
        public static SpriteSheet LightRunner { get; private set;}
        public static SpriteSheet DashedLightRunner { get; private set;}
        public static SpriteSheet[] NPCPirate { get; private set;}

        public static Texture2D Shadow { get; private set; }

        // NPC textures
        public static SpriteSheet NPC { get; private set; }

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
        public static Texture2D TutorialBottleBuilding { get; private set; }
        public static Texture2D ChangingRoom { get; private set; }

        public static Texture2D GenericBuildings { get; private set; }

        public static Texture2D MainMenuScroll { get; private set; }
        public static Texture2D UILeftEdge { get; private set; }
        public static Texture2D UIRightEdge { get; private set; }
        public static Texture2D UIFiller { get; private set; }
        public static SpriteSheet TutorialBook { get; private set; }
        public static Texture2D PowerUpBackground { get; private set; }
        public static Texture2D PowerUpBackgroundAvailable { get; private set; }
        public static Texture2D PowerUpBackgroundWhite { get; private set; }
        public static Texture2D Overlay { get; private set; }
        public static Texture2D Splash { get; private set; }
        public static Texture2D PickUpFlag { get; private set; }
        public static Texture2D DropOffFlag { get; private set; }

        //Workshop Progress 
        public static Texture2D Pixel; //Progress Bar
        public static Color ProgressBarColor = new Color(52, 94, 235);

        //Ship texture
        public static SpriteSheet ShipDark { get; private set; }
        public static SpriteSheet ShipLight { get; private set; }
        public static SpriteSheet LobbyShipDark { get; private set; }
        public static SpriteSheet LobbyShipLight { get; private set; }

        // Power-up textures
        public static SpriteSheet PowerUpToCollect { get; private set; }
        public static Texture2D PowerUpSpeed { get; private set; }
        public static Texture2D PowerUpInventoryUnion { get; private set; }
        public static Texture2D PowerUpItemDestroy { get; private set; }
        public static Texture2D PowerUpItemWildcard { get; private set; }
        public static Texture2D PowerUpStealReadyItem { get; private set; }
        public static Texture2D PowerUpBrawler { get; private set; }
        public static Texture2D PowerUpStealing { get; private set; }
        // Effect Animation
        public static SpriteSheet SpeedAnimation { get; private set; }
        public static SpriteSheet BubblesAnimation { get; private set; }
        public static SpriteSheet FishAnimation { get; private set; }
        public static SpriteSheet SparkleAnimation { get; private set; }

        //Generic
        public static Texture2D Bottle { get; private set; }

        // Shader
        public static Effect BlurEffect { get; private set; }
        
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
            DarkPirate = LoadPirateAnimation(content, "Dark", 32, 32);
            DashedDarkPirate = LoadPirateAnimation(content, "Dashed/Dark", 32, 32);
            LightPirate = LoadPirateAnimation(content, "Light", 32, 32);
            DashedLightPirate = LoadPirateAnimation(content, "Dashed/Light", 32, 32);
            DarkRunner = LoadPirateAnimation(content, "DarkRunner", 32, 64);
            DashedDarkRunner = LoadPirateAnimation(content, "Dashed/DarkRunner", 32, 64);
            LightRunner = LoadPirateAnimation(content, "LightRunner", 32, 64);
            DashedLightRunner = LoadPirateAnimation(content, "Dashed/LightRunner", 32, 64);
            Shadow = content.Load<Texture2D>("Art/Pirate/Shadow");
            NPCPirate = new SpriteSheet[] {
                LoadPirateAnimation(content, "NPC/NPC1", 32, 32),
                LoadPirateAnimation(content, "NPC/NPC2", 32, 32)
            };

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
            TutorialBottleBuilding = content.Load<Texture2D>("Art/Buildings/Extras/Bottle");
            ChangingRoom = content.Load<Texture2D>("Art/Buildings/ChangingRoom");
            GenericBuildings = content.Load<Texture2D>("map/generic-buildings");

            // UI
            MainMenuScroll = content.Load<Texture2D>("Art/UI/MainMenuScroll");
            UILeftEdge = content.Load<Texture2D>("Art/UI/UILeftEdge");
            UIRightEdge = content.Load<Texture2D>("Art/UI/UIRightEdge");
            UIFiller = content.Load<Texture2D>("Art/UI/UIFiller");
            PowerUpBackground = content.Load<Texture2D>("Art/UI/PowerUpBackground");
            PowerUpBackgroundAvailable = content.Load<Texture2D>("Art/UI/PowerUpBackgroundAvailable");
            PowerUpBackgroundWhite = content.Load<Texture2D>("Art/UI/PowerUpBackgroundWhite");
            Overlay = content.Load<Texture2D>("Art/UI/Overlay");
            Splash = content.Load<Texture2D>("Art/UI/Splash");
            PickUpFlag = content.Load<Texture2D>("Art/UI/PickUpFlag");
            DropOffFlag = content.Load<Texture2D>("Art/UI/DropOffFlag");
            TutorialBook = LoadTutorialBook(content);

            // Used for Progress Bar
            Pixel = new Texture2D(game.GraphicsDevice, 1, 1);
            Pixel.SetData(new[] { Color.White });

            // Ships
            ShipDark = LoadShipAnimation(content, "ShipDark");
            ShipLight = LoadShipAnimation(content, "ShipLight");
            LobbyShipDark = LoadShipAnimation(content, "LobbyShipDark");
            LobbyShipLight = LoadShipAnimation(content, "LobbyShipLight");

            // Power-up textures
            PowerUpToCollect = LoadPowerUpAnimation(content);
            PowerUpSpeed = content.Load<Texture2D>("Art/PowerUps/Speed");
            PowerUpInventoryUnion = content.Load<Texture2D>("Art/PowerUps/Union");
            PowerUpItemDestroy = content.Load<Texture2D>("Art/PowerUps/Placeholder/ItemDestroy");
            PowerUpItemWildcard = content.Load<Texture2D>("Art/PowerUps/Placeholder/ItemWildcard");
            PowerUpStealReadyItem = content.Load<Texture2D>("Art/PowerUps/Placeholder/StealReadyItem");
            PowerUpBrawler = content.Load<Texture2D>("Art/PowerUps/Brawler");
            PowerUpStealing = content.Load<Texture2D>("Art/PowerUps/Placeholder/Stealing");

            // Generic Animations
            var config = ConfigurationManager.GetConfig();
            SpeedAnimation = LoadGenericAnimation(content, "Animations/SpeedAnimation", 5, 0.2f);
            BubblesAnimation = LoadGenericAnimation(content, "Animations/Bubbles", 6, config.Animation.bubblesFrameDuration);
            FishAnimation = LoadGenericAnimation(content, "Animations/Fish", 4, config.Animation.fishFrameDuration);
            SparkleAnimation = LoadGenericAnimation(content, "Animations/SparkleAnimation", 9, 0.2f);

            Bottle = content.Load<Texture2D>("Art/Buildings/Extras/Bottle");

            // Shader
            BlurEffect = content.Load<Effect>("Shader/Blur");

            // Fonts
            Font = content.Load<SpriteFont>("Font/Font");
        }

        public static void AddPirateAnimations(SpriteSheet spriteSheet){
            var result = spriteSheet;
            result.DefineAnimation("idle", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(0.1))
                    .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(0.1));
            });
            result.DefineAnimation("front", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 2, duration: TimeSpan.FromSeconds(0.1))
                    .AddFrame(regionIndex: 3, duration: TimeSpan.FromSeconds(0.1));
            });
            result.DefineAnimation("back", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 4, duration: TimeSpan.FromSeconds(0.1))
                    .AddFrame(regionIndex: 5, duration: TimeSpan.FromSeconds(0.1));
            });
            result.DefineAnimation("left", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 6, duration: TimeSpan.FromSeconds(0.1))
                    .AddFrame(regionIndex: 7, duration: TimeSpan.FromSeconds(0.1));
            });
            result.DefineAnimation("right", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 8, duration: TimeSpan.FromSeconds(0.1))
                    .AddFrame(regionIndex: 9, duration: TimeSpan.FromSeconds(0.1));
            });
            result.DefineAnimation("knockout", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 10, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 11, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 12, duration: TimeSpan.FromSeconds(0.2));
            });
        }

        private static SpriteSheet LoadPirateAnimation(ContentManager content, string pirateName, int width, int height){
            Texture2D texture = content.Load<Texture2D>($"Art/Pirate/{pirateName}");
            Texture2DAtlas atlas = Texture2DAtlas.Create($"Atlas/{pirateName}", texture, width, height);
            SpriteSheet result = new SpriteSheet($"SpriteSheet/{pirateName}", atlas);
            AddPirateAnimations(result);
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

        private static SpriteSheet LoadPowerUpAnimation(ContentManager content){
            Texture2D texture = content.Load<Texture2D>($"Art/PowerUps/Powerup");
            Texture2DAtlas atlas = Texture2DAtlas.Create($"Atlas/PowerUps/Powerup", texture, 32, 32);
            SpriteSheet result = new SpriteSheet($"SpriteSheet/PowerUps/Powerup", atlas);
            result.DefineAnimation("default", builder =>
            {
                builder.IsLooping(true)
                    .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 2, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 3, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 4, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 5, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 6, duration: TimeSpan.FromSeconds(0.2));
            });
            result.DefineAnimation("open", builder =>
            {
                builder.IsLooping(false)
                    .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(0.2))
                    .AddFrame(regionIndex: 7, duration: TimeSpan.FromSeconds(0.5));
            });

            return result;
        }

        private static SpriteSheet LoadGenericAnimation(ContentManager content, string filePath, int steps, float frameTime)
        {
            Texture2D texture = content.Load<Texture2D>($"Art/{filePath}");
            Texture2DAtlas atlas = Texture2DAtlas.Create($"Atlas/{filePath}", texture, 32, 32);
            SpriteSheet result = new SpriteSheet($"SpriteSheet/{filePath}", atlas);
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

        private static SpriteSheet LoadTutorialBook(ContentManager content)
        {
            Texture2D texture = content.Load<Texture2D>($"Art/UI/TutorialBook");
            Texture2DAtlas atlas = Texture2DAtlas.Create($"Atlas/UI/TutorialBook", texture, 114, 64);
            SpriteSheet result = new SpriteSheet($"SpriteSheet/UI/TutorialBook", atlas);
            result.DefineAnimation("closed", builder =>
            {
                builder.IsLooping(false)
                .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(1.0));        
            });
            result.DefineAnimation("open", builder =>
            {
                builder.IsLooping(false)
                .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(1.0))
                .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(1.0));        
            });
            result.DefineAnimation("next_page", builder =>
            {
                builder.IsLooping(false)
                .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(0.2))
                .AddFrame(regionIndex: 2, duration: TimeSpan.FromSeconds(0.2))
                .AddFrame(regionIndex: 3, duration: TimeSpan.FromSeconds(0.2))
                .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(1.0));        
            });
            result.DefineAnimation("previous_page", builder =>
            {
                builder.IsLooping(false)
                .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(0.2))
                .AddFrame(regionIndex: 3, duration: TimeSpan.FromSeconds(0.2))
                .AddFrame(regionIndex: 2, duration: TimeSpan.FromSeconds(0.2))
                .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(1.0));        
            });
            return result;
        }
    }
}
