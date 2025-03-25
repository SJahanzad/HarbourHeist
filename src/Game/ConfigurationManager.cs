using System; using System.IO;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace GameLab
{
    public class ConfigurationManager
    {
        // Configuration object: contains a field for each configuration value
        // in the JSON file
        public class Config {
            // Player movement configurations
            public float MaxPlayerVelocity { get; set; }
            public float PlayerAcceleration { get; set; }
            public float PlayerDeceleration { get; set; }
            public float PlayerHitboxRadius { get; set; }

            // Player dash configurations
            public float DashMaxVelocityFactor { get; set; }
            public float DashDuration { get; set; }
            public float DashCooldown { get; set; }
            public float DashAccelerationFactor { get; set; }
            public float DashDecelerationFactor { get; set; }

            // Player-building interaction 
            public int PlayerRange { get; set; } // Measured in number of squares (for now at least)

            // Item source buildings
            // How long it takes to pick up an item (seconds)
            public float ItemSourcePickUpDuration { get; set; } 
            // How long a player can release the pick up button before the pick up is cancelled 
            // (seconds)
            public float ItemSourceCancelThreshold { get; set; }

            //Ship config

            public int ShipWidth { get; set; }
            public int ShipHeight { get; set; }

            // Round configuration
            public Dictionary<String, int> OrderList; //convert upon load, otherwise the json load gets messy

            // NPC configuration
            public class NPCConfig {
                public int NumNPCs { get; set; }
                public float MaxVelocity { get; set; }
                public float Acceleration { get; set; }
                public float Deceleration { get; set; }
                public int HitboxRadius { get; set; }
            }
            public NPCConfig NPC { get; set; }

            // Power-up configuration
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

                public SpeedConfig Speed { get; set; }
                public InventoryUnionConfig InventoryUnion { get; set; }
            }

            public PowerUpConfig PowerUp { get; set; }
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
        public static void Update()
        {
            _keyboardInputWrapper.Update();
            
            if (_keyboardInputWrapper.IsButtonPressed(Keys.F5))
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
                using (StreamReader r = new StreamReader("Content/config.json"))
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
