using System;
using System.Collections.Generic;
using MonoGame.Extended.Tiled;
using TiledCS;
using TiledMap = MonoGame.Extended.Tiled.TiledMap;

namespace GameLab
{
    public class TiledHelper
    {
        public static readonly string MAP_FOLDER = "Content/map/";

        // Map from GID to tile properties
        public Dictionary<int, Dictionary<string, TiledProperty>> PropertyMap { get; private set; }

        public TiledHelper(string mapName)
        {
            PropertyMap = new Dictionary<int, Dictionary<string, TiledProperty>>();
        
            var map = new TiledCS.TiledMap($"{MAP_FOLDER}/{mapName}.tmx");
            var tilesets = map.GetTiledTilesets(MAP_FOLDER);

            Dictionary<string, int> firstGIDs = new Dictionary<string, int>();
            foreach (var pair in tilesets)
            {
                int firstGID = pair.Key;
                var tileset = pair.Value;
                
                foreach (var tile in tileset.Tiles)
                {
                    int gid = firstGID + tile.id;

                    var properties = tile.properties;
                    PropertyMap[gid] = new Dictionary<string, TiledProperty>();

                    foreach (var property in properties)
                    {
                        PropertyMap[gid][property.name] = property;
                    }
                }

            }
        }

        public Building[,] ComputeMap(GameLabGame game, TiledMap _tiledMap)
        {
            // Get dimensions in number of tiles
            var prototypeLayer = _tiledMap.GetLayer<TiledMapTileLayer>("prototype");

            var numSquaresX = prototypeLayer.Width;
            var numSquaresY = prototypeLayer.Height;

            Building[,] map = new Building[numSquaresY, numSquaresX];
            
            var buildingLayer = _tiledMap.GetLayer<TiledMapTileLayer>("buildings");

            // Go through building layer 
            // TODO: Hanlde buildings that can be more than 1 tile big
            foreach (var tile in buildingLayer.Tiles)
            {
                var x = tile.X;
                var y = tile.Y;
                var gid = tile.GlobalIdentifier;

                if (gid == 0)
                {
                    // Empty tile
                    continue;
                }

                var properties = this.PropertyMap[gid];

                if (!properties.ContainsKey("Name"))
                {
                    System.Console.WriteLine("WARNING: No property \"Name\" for tile at " + x + ", " + y);
                    continue;
                }
                
                var tileName = properties["Name"].value;
                switch (tileName)
                {
                    case "cooper":
                        map[y, x] = new Workshop(game, x, y, WorkshopConfigManager.GetConfig(WorkshopType.Cooper));
                        break;
                    case "mine":
                        map[y, x] = new ItemSourceBuilding(game, x, y, 1, 1, Item.Iron);
                        break;
                    case "lumberjack":
                        map[y, x] = new ItemSourceBuilding(game, x, y, 1, 1, Item.Wood);
                        break;
                    case "ship0":
                        map[y, x] = new Ship(game, x, y, 0);
                        break;
                    case "ship1":
                        map[y, x] = new Ship(game, x, y, 1);
                        break;
                    default:
                        System.Console.WriteLine("WARNING: Unknown building type: " + tileName);
                        break;
                }
            }

            // Go through protoype layer to add paths, water, ...
            foreach (var tile in prototypeLayer.Tiles)
            {
                var x = tile.X;
                var y = tile.Y;
                var gid = tile.GlobalIdentifier;

                if (gid == 0)
                {
                    // Empty tile
                    continue;
                }

                if (map[y, x] != null)
                {
                    // Building already exists
                    continue;
                }

                var properties = this.PropertyMap[gid]; 
                if (!properties.ContainsKey("Name"))
                {
                    System.Console.WriteLine("WARNING: No name property for tile at " + x + ", " + y);
                    continue;
                }

                var tileName = this.PropertyMap[gid]["Name"].value;
                switch (tileName)
                {
                    case "path":
                        map[y, x] = new Path(game, x, y, 1, 1);
                        break;
                    case "water":
                        map[y, x] = new Water(game, x, y, 1, 1);
                        break;
                    default:
                        System.Console.WriteLine("WARNING: Unknown tile type: " + tileName + " at " + x + ", " + y + "(assuming water)");
                        // If we don't assume water, the game would probably crash down the line
                        // This behaviour is much nicer during debugging
                        map[y, x] = new Water(game, x, y, 1, 1);
                        break;
                }
            }

            return map;

        }
    }
}

