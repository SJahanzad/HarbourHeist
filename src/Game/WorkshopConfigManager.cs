using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace GameLab
{
    /**
     * Enum representing the different types of workshops.
     */
    public enum WorkshopType
    {
        Cooper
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
    }

    public static class WorkshopConfigManager
    {
        private static Dictionary<WorkshopType, WorkshopConfig> _workshopConfigs = new Dictionary<WorkshopType, WorkshopConfig>();

        /**
         * Initializes the building config manager.
         */
        public static void Initialize()
        {
            LoadConfig();
        }

        /**
         * Loads the building configuration from the JSON file.
         */
        public static void LoadConfig()
        {
            Console.WriteLine("Loading workshop config...");

            // ConfigFile configFile;
            List<WorkshopConfig> configFile;

            // Read configs from JSON file
            try
            {
                using (StreamReader r = new StreamReader("workshops.json"))
                {
                    string json = r.ReadToEnd();
                    configFile = JsonConvert.DeserializeObject<List<WorkshopConfig>>(json);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error loading building config: " + e.Message);
                throw e;
            }

            // Convert array to dictionary
            foreach (WorkshopConfig config in configFile)
            {
                System.Console.WriteLine("Loaded workshop config: " + config.Type);
                _workshopConfigs[config.Type] = config;
            }
        }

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
    }
}
