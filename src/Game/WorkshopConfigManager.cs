using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;

namespace GameLab
{
    /**
     * Enum representing the different types of workshops.
     */
    public enum WorkshopType
    {
        Cooper,
        Well,
        Smith,
        Carpenter,
        Market,
        FishingShop,
        AnchorSmith,
        Brewery
    }

    /**
     * Configuration object: contains all the fields that 
     * defines a workshop in the game.
     */
    public class WorkshopConfig
    {
        public WorkshopType Type { get; set; }

        public Item[] Ingredients { get; set; }

        // The type of item that the building can craft
        public Item Output { get; set; }

        // How many of each ingredient can be stored in the building
        public int StorageLimit { get; set; }

        // How long it takes to craft the output (seconds)
        public float CraftingDuration { get; set; }

        // Width and height in number of tiles
        public int Width { get; set; }
        public int Height { get; set; }

        /**
         * Update existing config with new values.
         */
        public void Update(WorkshopConfig newConfig)
        {
            Ingredients = newConfig.Ingredients;
            Output = newConfig.Output;
            StorageLimit = newConfig.StorageLimit;
            CraftingDuration = newConfig.CraftingDuration;
            Width = newConfig.Width;
            Height = newConfig.Height;
        }
    }

    public static class WorkshopConfigManager
    {
        private static Dictionary<WorkshopType, WorkshopConfig> _workshopConfigs = new Dictionary<WorkshopType, WorkshopConfig>();
        private static KeyboardInputWrapper _keyboardInputWrapper = new KeyboardInputWrapper();

        /**
         * Initializes the building config manager.
         */
        public static void Initialize()
        {
            LoadConfig();
        }

        /**
         * Updates the workshop configuration manager.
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
         * Loads the building configuration from the JSON file.
         */
        public static void LoadConfig()
        {
            Console.WriteLine("Loading workshop config...");

            // ConfigFile configFile;
            List<WorkshopConfig> configFile = new List<WorkshopConfig>();

            // Read configs from JSON file
            try
            {
                using (StreamReader r = new StreamReader("Content/Config/workshops.json"))
                {
                    string json = r.ReadToEnd();
                    configFile = JsonConvert.DeserializeObject<List<WorkshopConfig>>(json);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error loading building config: " + e.Message);
            }

            // Convert array to dictionary
            foreach (WorkshopConfig config in configFile)
            {
                System.Console.WriteLine("Loaded workshop config: " + config.Type);

                if (_workshopConfigs.ContainsKey(config.Type))
                {
                    // Config already exists, overwrite it
                    WorkshopConfig existingConfig = _workshopConfigs[config.Type];
                    existingConfig.Update(config);
                }
                _workshopConfigs[config.Type] = config;
            }
        }

        /**
         * Get the configuration for a specific building type.
         * If the config is not passed by reference, then reloading
         * the config will not update the config in the game.
         */
        public static WorkshopConfig GetConfig(WorkshopType workshopType)
        {
            if (_workshopConfigs == null)
            {
                LoadConfig();
            }

            if (!_workshopConfigs.ContainsKey(workshopType))
            {
                throw new Exception("Workshop config not found: " + workshopType);
            }

            return _workshopConfigs[workshopType];
        }

        /**
         * Get the workshop type from an item.
         */
        public static WorkshopType GetWorkshopTypeFromItem(Item item) {
            foreach (var workshop in _workshopConfigs) {
                if (workshop.Value.Output == item) {
                    return workshop.Key;
                }
            }
            throw new Exception("Workshop config not found: " + item);
        }
    }
}
