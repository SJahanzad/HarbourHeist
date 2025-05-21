using System;
using System.IO;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class ConfigurationManager
    {
        // Configuration object: contains a field for each configuration value
        // in the JSON file
        public class Config {
            
            public class UIConfig
            {
                public int ItemIconSize { get; set; }
                public float ItemFontScale { get; set;}
                public float PlayerFontScale { get; set;}
                public float InventoryOpenDuration { get; set; }
                public float RumbleDuration { get; set; }
                public float LongRumbleDuration { get; set; }
                public float SplashScreenDuration { get; set; }
                public class ItemFlagConfig
                {
                    public float AnimationSpeed { get; set; }
                    public float AnimationScale { get; set; }
                    public float TextureScale { get; set; }
                }

                public ItemFlagConfig ItemFlag { get; set; }

                public class WorkshopProgressBarConfig
                {
                    public float Height { get; set; }
                    public string Color { get; set; }
                    public float MarginBottom { get; set; }
                }

                public WorkshopProgressBarConfig WorkshopProgressBar { get; set; }

                public class IteamReadyIndicatorConfig
                {
                    public float MaxScale { get; set; }
                    public float MinScale { get; set; }
                    public float AnimationSpeed { get; set; }
                }

                public IteamReadyIndicatorConfig ItemReadyIndicator { get; set; }

                public class WorkshopSpotlightConfig
                {
                    public bool Enabled { get; set; }
                    public float Duration { get; set; }
                    public float CountdownDuration { get; set; }
                }

                public WorkshopSpotlightConfig WorkshopSpotlight { get; set; }
            }

            public class AudioConfig
            {
                public float MusicVolume { get; set; }
                public float SoundEffectVolume { get; set; }
            }

            public class RLServerConfig 
            {
                public int Port { get; set; }
            }

            public class PlayerConfig
            {
                public float MaxSpeed { get; set; }
                public float MaxForce { get; set; }
                public float CoefficientOfRestitution { get; set; }
                public float StoppingTime { get; set; } 
                public float Mass { get; set; } 

                public float HitboxRadius { get; set; }

                // Player dash configurations
                public class DashConfiguration
                {
                    public float MaxSpeedMultiplier { get; set; }
                    public float MaxForceMultiplier { get; set; }
                    public float Duration { get; set; }
                    public float Cooldown { get; set; }
                }
                public DashConfiguration Dash { get; set; }

                // Player-building interaction 
                public int PlayerRange { get; set; } // Measured in number of squares (for now at least)

                // Player inventory
                public int InventorySize { get; set; }

                // Player characters
                public Dictionary<string, Dictionary<string, float>> Characters { get; set; }
                public List<string> PlayerCharacters { get; set; }
            }

            // Order list configuration
            [JsonProperty("OrderList")]
            public Dictionary<string, int> OrderList { get; set; }

            [JsonProperty("AllowedOrderItems")]
            public Dictionary<string, List<string>> AllowedOrderItems { get; set; }

            public class NPCConfig {
                public int NumNPCs { get; set; }
                public float MaxSpeed { get; set; }
                public float MaxForce { get; set; }
                public float CoefficientOfRestitution { get; set; }
                public float HitboxRadius { get; set; }
                public float StoppingTime { get; set; } 
                public float Mass { get; set; } 
                public bool DebugMode { get; set; }
            }

            public class PowerUpConfig {
                public float DespawnTime { get; set; }
                public float MaxPowerUpsOnMap { get; set; }
                public float SpawnsPerSecond { get; set; }

                public class TimeBasedPowerUpConfig {
                    public float Duration { get; set; }
                }

                public class UsesBasedPowerUpConfig {
                    public int Uses { get; set; }
                }

                public class SpeedConfig : TimeBasedPowerUpConfig {
                    public float Factor { get; set; }
                }

                public class InventoryUnionConfig : UsesBasedPowerUpConfig { }
                public class ItemDestroyConfig : UsesBasedPowerUpConfig { }
                public class ItemWildcardConfig : UsesBasedPowerUpConfig { }
                public class StealReadyItemConfig : UsesBasedPowerUpConfig { }
                public class BrawlConfig : UsesBasedPowerUpConfig { }
                public class StealingConfig : UsesBasedPowerUpConfig { }
                public SpeedConfig Speed { get; set; }
                public InventoryUnionConfig InventoryUnion { get; set; }
                public ItemDestroyConfig ItemDestroy { get; set; }
                public ItemWildcardConfig ItemWildcard { get; set; }
                public StealReadyItemConfig StealReadyItem { get; set; }
                public BrawlConfig Brawl { get; set; }
                public StealingConfig Stealing { get; set; }
                public Dictionary<PowerUp, double> Distribution { get; set; }

            }

            public class DroppedItemConfig {
                public float DespawnTime { get; set; }
                public float TextureScale { get; set; }
                public float HitboxRadius { get; set; }
            }

            public class AnimationConfig
            {
                public float bubblesSpawnRate { get; set; }
                public float fishSpawnRate { get; set; }
                public float bubblesFrameDuration { get; set; }
                public float fishFrameDuration { get; set; }
            }

            public UIConfig UI { get; set; }
            public AudioConfig Audio { get; set; }
            public RLServerConfig RLServer { get; set; }
            public PlayerConfig Player { get; set; }
            public NPCConfig NPC { get; set; }
            public PowerUpConfig PowerUp { get; set; }
            public DroppedItemConfig DroppedItem { get; set; }
            public AnimationConfig Animation { get; set; }
        }

        private static KeyboardInputWrapper _keyboardInputWrapper = new KeyboardInputWrapper();

        private static Config config;

        /**
         * Initializes the configuration manager.
         * This should be called early in GameLabGame.Initialize().
         */
        public static void Initialize()
        {
            LoadConfig();
        }

        /**
         * Updates the configuration manager.
         * This should be called in GameLabGame.Update().
         */
        public static void Update(GameTime gameTime)
        {
            _keyboardInputWrapper.Update(gameTime);
            if (_keyboardInputWrapper.IsButtonDown(Keys.F5))
            {
                LoadConfig();
            }
        }

        /**
         * Exposes the configuration object to the rest of the application.
         */ 
        public static Config GetConfig()
        {
            // Ensure configuration has been loaded
            if (config == null)
            {
                LoadConfig();
            }
            return config;
        }

        
        /**
         * Loads the configuration file into the config object.
         */
        public static void LoadConfig()
        {
            Console.WriteLine("Loading configuration...");
            try 
            {
                using (StreamReader r = new StreamReader("Content/Config/config.json"))
                {
                    string json = r.ReadToEnd();

                    config = JsonConvert.DeserializeObject<Config>(json);
                }
            }
            catch (FileNotFoundException e)
            {
                System.Console.WriteLine("Missing configuration file: " + e.Message);
                //throw e;
            }
        }

        public static void SaveConfig(Config config){
            
        }
    }
}
