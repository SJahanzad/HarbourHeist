using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Tiled;
using MonoGame.Extended.Tiled.Renderers;
using MonoGame.Extended.ViewportAdapters;
using TiledCS;
using TiledMap = MonoGame.Extended.Tiled.TiledMap;

namespace GameLab
{
    public class MapManager
    {
        private TiledMap _tiledMap;
        private TiledMapRenderer _tiledMapRenderer;

        public OrthographicCamera Camera { get; private set; }
        public SpriteBatchWrapper SpriteBatch { get; private set; }

        public Vector2[] SpawnLocations { get; private set; }

        public Vector2[] OrderListLocations { get; private set; }

        public Vector2[] FixedPowerupLocations { get; private set; }

        public Building[,] Map { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }    

        public int NumSquaresX { get; private set; }
        public int NumSquaresY { get; private set; }

        public Ship Ship0 { get; private set; }
        public Ship Ship1 { get; private set; }

        public NPC[] NPCs { get; private set; } 
        public int NumNPCs { get; private set; }

        private string _mapName;

        private GameLabGame _game;

        // Map from GID to tile properties
        public Dictionary<int, Dictionary<string, TiledProperty>> PropertyMap { get; private set; }

        public MapManager(GameLabGame game, string mapName, int numNPCs = 0)
        {
            PropertyMap = new Dictionary<int, Dictionary<string, TiledProperty>>();

            NumNPCs = numNPCs;
            _mapName = mapName;
            _game = game;

            var Map = new TiledCS.TiledMap($"Content/map/{mapName}.tmx");
            var tilesets = Map.GetTiledTilesets("Content/map/");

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

        /**
         * Load the content for the map.
         * @param content The content manager.
         * @param graphics The graphics device.
         * @param window The game window.
         */
        public void LoadContent(ContentManager content, GraphicsDevice graphics, GameWindow window)
        {
            // Load Map
            _tiledMap = content.Load<TiledMap>($"map/{_mapName}");
            _tiledMap.GetLayer("prototype").Opacity = 0;
            _tiledMap.GetLayer("buildings").Opacity = 0;
            _tiledMapRenderer = new TiledMapRenderer(graphics, _tiledMap);

            // Get Map width and height
            var mapLayer = _tiledMap.GetLayer<TiledMapTileLayer>("map");
            var prototypeLayer = _tiledMap.GetLayer<TiledMapTileLayer>("prototype");

            var mapWidth = (mapLayer.Width - 1) * mapLayer.TileWidth;
            var mapHeight = (mapLayer.Height - 1) * mapLayer.TileHeight;
            Width = mapWidth;// * Constants.TileSize;
            Height = mapHeight;// * Constants.TileSize;

            NumSquaresX = prototypeLayer.Width;
            NumSquaresY = prototypeLayer.Height;
            Console.WriteLine($"{NumSquaresX}, {NumSquaresY}");


            // Set camera zoom and position
            var viewportAdapter = new BoxingViewportAdapter(
                window,
                graphics,
                mapWidth,
                mapHeight
            );

            Camera = new OrthographicCamera(viewportAdapter);
            Camera.LookAt(new Vector2(
                _tiledMap.WidthInPixels / 2,
                _tiledMap.HeightInPixels / 2
            ));

            SpriteBatch = new SpriteBatchWrapper(_game, graphics, Camera);

            // Read in object layer
            var objectLayer = _tiledMap.GetLayer<TiledMapObjectLayer>("objects");

            SpawnLocations = new Vector2[4];
            OrderListLocations = new Vector2[2];
            FixedPowerupLocations = new Vector2[2];

            foreach (var obj in objectLayer.Objects)
            {
                if (obj.Properties.ContainsKey("Name"))
                {
                    var name = obj.Properties["Name"];

                    var location = new Vector2(obj.Position.X, obj.Position.Y);

                    switch (name)
                    {
                        case "spawn1":
                            SpawnLocations[0] = location;
                            break;
                        case "spawn2":
                            SpawnLocations[1] = location;
                            break;
                        case "spawn3":
                            SpawnLocations[2] = location;
                            break;
                        case "spawn4":
                            SpawnLocations[3] = location;
                            break;
                        case "orderlist0":
                            OrderListLocations[0] = location;
                            break;
                        case "orderlist1":
                            OrderListLocations[1] = location;
                            break;
                        case "powerup1":
                            FixedPowerupLocations[0] = location;
                            break;
                        case "powerup2":
                            FixedPowerupLocations[1] = location;
                            break;
                    }
                }
            }

            ComputeMap(_mapName);
        }

        /**
         * Update the map and all the buildings on it.
         * @param gameTime The game time.
         */
        public void Update(GameTime gameTime)
        {
            _tiledMapRenderer.Update(gameTime);

            // Update buildings
            for (int i = 0; i < Map.GetLength(0); i++)
            {
                for (int j = 0; j < Map.GetLength(1); j++)
                {
                    Map[i, j].Update(gameTime);
                }
            }

            // Update NPCs
            for (int i = 0; i < NumNPCs; i++)
            {
                if (NPCs[i] != null)
                {
                    NPCs[i].Update(gameTime);
                }
            }
        }

        /**
         * Draw the map and all the buildings on it.
         * @param gameTime The game time.
         */
        public void Draw(GameTime gameTime)
        {
            _tiledMapRenderer.Draw(Camera.GetViewMatrix());

            SpriteBatch.Begin();

            // Draw buildings
            for (int i = 0; i < Map.GetLength(0); i++)
            {
                for (int j = 0; j < Map.GetLength(1); j++)
                {
                    Map[i, j].Draw(gameTime, SpriteBatch);
                }
            }

            // Draw NPCs
            for (int i = 0; i < NumNPCs; i++)
            {
                if (NPCs[i] != null)
                {
                    NPCs[i].Draw(SpriteBatch);
                }
            }

            SpriteBatch.End();
        }


        public void ComputeMap(string mapName)
        {
            // Get dimensions in number of tiles
            var prototypeLayer = _tiledMap.GetLayer<TiledMapTileLayer>("prototype");

            var numSquaresX = prototypeLayer.Width;
            var numSquaresY = prototypeLayer.Height;

            Map = new Building[numSquaresY, numSquaresX];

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
                        Map[y, x] = new Workshop(_game, x, y, WorkshopConfigManager.GetConfig(WorkshopType.Cooper));
                        break;
                    case "well":
                        Map[y, x] = new Workshop(_game, x, y, WorkshopConfigManager.GetConfig(WorkshopType.Well));
                        break;
                    case "smith":
                        Map[y, x] = new Workshop(_game, x, y, WorkshopConfigManager.GetConfig(WorkshopType.Smith));
                        break;
                    case "carpenter":
                        Map[y, x] = new Workshop(_game, x, y, WorkshopConfigManager.GetConfig(WorkshopType.Carpenter));
                        break;
                    case "market":
                        Map[y, x] = new Workshop(_game, x, y, WorkshopConfigManager.GetConfig(WorkshopType.Market));
                        break;
                    case "mine":
                        Map[y, x] = new ItemSourceBuilding(_game, x, y, 1, 1, Item.Iron);
                        break;
                    case "forest":
                        Map[y, x] = new ItemSourceBuilding(_game, x, y, 1, 1, Item.Wood);
                        break;
                    case "lobby_dark":
                        Map[y, x] = new LobbyShip(_game, x, y, _game.Team0);
                        break;
                    case "ship_dark":
                        Ship shipDark = new Ship(_game, x, y, 0, mapName);
                        Map[y, x] = shipDark;
                        Ship0 = shipDark;
                        break;
                    case "lobby_light":
                        Map[y, x] = new LobbyShip(_game, x, y, _game.Team1);
                        break;
                    case "ship_light":
                        Ship shipLight = new Ship(_game, x, y, 1, mapName);
                        Map[y, x] = shipLight;
                        Ship1 = shipLight;
                        break;
                    case "tutorial":
                        Map[y, x] = new TutorialBuilding(_game, x, y);
                        break;
                    case "changing_room":
                        Map[y, x] = new ChangingRoom(_game, x, y);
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

                if (Map[y, x] != null)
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
                        Map[y, x] = new Path(_game, x, y, 1, 1);
                        break;
                    case "water":
                        Map[y, x] = new Water(_game, x, y, 1, 1);
                        break;
                    default:
                        System.Console.WriteLine("WARNING: Unknown tile type: " + tileName + " at " + x + ", " + y + "(assuming water)");
                        // If we don't assume water, the game would probably crash down the line
                        // This behaviour is much nicer during debugging
                        Map[y, x] = new Water(_game, x, y, 1, 1);
                        break;
                }
            }
        }

        /**
         * Call this function before players start to use this map.
         */
        public void ActivateMap()
        {
            _game.World.Clear();

            // Add the players to the world
            for (int i = 0; i < _game.Players.Length; i++)
            {
                _game.Players[i].AddToWorld(SpawnLocations[i] / Constants.TileSize);
            }

            // Add the buildings to the world
            for (int i = 0; i < Map.GetLength(0); i++)
            {
                for (int j = 0; j < Map.GetLength(1); j++)
                {
                    if (Map[i, j] != null)
                    {
                        Map[i, j].AddToWorld();
                    }
                }
            }

            // NPCs
            NPCs = new NPC[NumNPCs];
            Random random = new Random();

            for (int i = 0; i < NumNPCs; i++)
            {
                int x = random.Next(NumSquaresX);
                int y = random.Next(NumSquaresY);

                while (Map[y, x].Solid)
                {
                    x = random.Next(NumSquaresX);
                    y = random.Next(NumSquaresY);
                }

                NPCs[i] = new NPC(_game, Map);
                NPCs[i].AddToWorld(new Vector2(x, y) / Constants.TileSize);
            }
        }

        public void DeactivateMap()
        {
            _game.World.Clear();
        }
    }
}

