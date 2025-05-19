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
using Physics = nkast.Aether.Physics2D.Common;

namespace GameLab
{
    public class MapManager
    {
        private TiledMap _tiledMap;
        private TiledCS.TiledMap _tiledMapCS;
        private TiledMapRenderer _tiledMapRenderer;
        public OrthographicCamera Camera { get; private set; }
        public SpriteBatchWrapper SpriteBatch { get; private set; }
        public Vector2[] SpawnLocationsLight { get; private set; }
        public Vector2[] SpawnLocationsDark { get; private set; }
        public Vector2[] OrderListLocations { get; private set; }
        public Vector2 OrderListItemSize { get; private set; }
        public List<Vector2> FixedPowerupLocations { get; private set; }
        public List<PowerUp> FixedPowerupTypes { get; private set; }
        public Building[,] Map { get; private set; }

        public int NumSquaresX { get; private set; }
        public int NumSquaresY { get; private set; }

        public NPC[] NPCs { get; private set; } 
        public int NumNPCs { get; private set; }

        public int PixelWidth { get; private set; }
        public int PixelHeight { get; private set; }    
        public Ship Ship0 { get; private set; }
        public Ship Ship1 { get; private set; }
    
        private Dictionary<Item, int> _mockOrderList;

        // Dropped items
        public List<DroppedItem> DroppedItems { get; set; } = new List<DroppedItem>();
        
        // Power-ups
        public List<PowerUpToCollect> PowerUpsToCollect { get; set; }
        public HashSet<PowerUpToCollect> FixedPowerUps;

        public AnimationManager AnimationManager { get; private set; }

        private string _mapName;
        public string MapName { get; }

        private GameLabGame _game;

        // Map from GID to tile properties
        public Dictionary<int, Dictionary<string, TiledProperty>> PropertyMap { get; private set; }

        public List<TiledMapPropertyValue> Texts { get; private set; }
        public List<Vector2> TextPositions { get; private set; }
        public List<float> TextSizes { get; private set; }
        public CollisionLoader CollisionLoader { get; private set; }

        public HighlightManager IntroHighlightManager { get; private set; }
        public Dictionary<WorkshopType, List<Vector2>> WorkshopLocations { get; private set; }

        private Dictionary<string, int> _tileSetCollumnCounts;
        private Dictionary<string, int> _firstGIDs = new Dictionary<string, int>();
        
        public List<Point> NPCTargets { get; private set; }

        public MapManager(GameLabGame game, string mapName, int numNPCs = 0)
        {
            PropertyMap = new Dictionary<int, Dictionary<string, TiledProperty>>();
            FixedPowerUps = new HashSet<PowerUpToCollect>();
            PowerUpsToCollect = new List<PowerUpToCollect>();
            AnimationManager = new AnimationManager();
            WorkshopLocations = new Dictionary<WorkshopType, List<Vector2>>();

            NumNPCs = numNPCs;
            _mapName = mapName;
            MapName = mapName;
            _game = game;

            _tiledMapCS = new TiledCS.TiledMap($"Content/map/{mapName}.tmx");
            var tilesets = _tiledMapCS.GetTiledTilesets("Content/map/");

            CollisionLoader = new CollisionLoader(_game.World, Constants.TileSize, _tiledMapCS);

            Texts = new List<TiledMapPropertyValue>();
            TextPositions = new List<Vector2>();
            TextSizes = new List<float>();

            _tileSetCollumnCounts = new Dictionary<string, int>();
            _firstGIDs = new Dictionary<string, int>();
            
            foreach (var pair in tilesets)
            {
                int firstGID = pair.Key;
                var tileset = pair.Value;

                // Get the name of the tileset
                _firstGIDs[tileset.Name] = firstGID;

                // Get the number of columns in the tileset
                _tileSetCollumnCounts.Add(tileset.Name, tileset.Columns);

                foreach (var tile in tileset.Tiles)
                {
                    int gid = firstGID + tile.id;

                    // Skip empty tiles
                    if (gid == 0)
                    {
                        continue;
                    }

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
            _tiledMap.GetLayer("generic-buildings").Opacity = 0;
            _tiledMapRenderer = new TiledMapRenderer(graphics, _tiledMap);

            // Get Map width and height
            var mapLayer = _tiledMap.GetLayer<TiledMapTileLayer>("map");
            var prototypeLayer = _tiledMap.GetLayer<TiledMapTileLayer>("prototype");

            var mapWidth = (mapLayer.Width - 1) * mapLayer.TileWidth;
            var mapHeight = (mapLayer.Height - 1) * mapLayer.TileHeight;
            PixelWidth = mapWidth;
            PixelHeight = mapHeight;

            IntroHighlightManager = new HighlightManager(_game, Color.Black * 0.7f, fadeIn: false, pixelWidth: PixelWidth, pixelHeight: PixelHeight);

            NumSquaresX = prototypeLayer.Width;
            NumSquaresY = prototypeLayer.Height;

            int itemIconSize = ConfigurationManager.GetConfig().UI.ItemIconSize;
            OrderListItemSize = Vector2.One * itemIconSize * 3;
            OrderListLocations = new Vector2[2];
            OrderListLocations[0] = new Vector2(100, PixelHeight - OrderListItemSize.Y + 10);
            OrderListLocations[1] = new Vector2(PixelWidth - PixelWidth/3 - 50, PixelHeight - OrderListItemSize.Y + 10);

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
            SpriteBatch.LoadContent();

            // Read in object layer
            var objectLayer = _tiledMap.GetLayer<TiledMapObjectLayer>("objects");
            var textLayer = _tiledMap.GetLayer<TiledMapObjectLayer>("texts");

            SpawnLocationsLight = new Vector2[2];
            SpawnLocationsDark = new Vector2[2];
            int indexLight = 0;
            int indexDark = 0;

            FixedPowerupLocations = new List<Vector2>();
            FixedPowerupTypes = new List<PowerUp>();

            foreach (var obj in objectLayer.Objects)
            {
                if (obj.Properties.ContainsKey("Name"))
                {
                    var name = obj.Properties["Name"];

                    var location = new Vector2(obj.Position.X, obj.Position.Y);

                    switch (name)
                    {
                        case "spawn":
                            var team = obj.Properties["Team"];
                            
                            if (team == "light")
                            {
                                SpawnLocationsLight[indexLight++] = location;
                            }
                            else if (team == "dark")
                            {
                                SpawnLocationsDark[indexDark++] = location;
                            }
                            else
                            {
                                throw new Exception($"Found spawn location with invalid team name {team}");
                            }
                            break;
                        case "orderlist0":
                            OrderListLocations[0] = location;
                            break;
                        case "orderlist1":
                            OrderListLocations[1] = location;
                            break;
                        case "powerup":
                            FixedPowerupLocations.Add(location);
                            PowerUp powerupType = PowerUp.None;
                            if (obj.Properties.ContainsKey("PowerupType")) {
                                powerupType = (PowerUp)Enum.Parse(typeof(PowerUp), obj.Properties["PowerupType"]);
                            }
                            FixedPowerupTypes.Add(powerupType);
                            break;
                        default:
                            throw new Exception($"Found unknown object type '{name}' in map {_mapName}");
                    }
                }
            }

            if (textLayer != null) {
                Console.WriteLine("Text layer found");
                foreach (var obj in textLayer.Objects) {
                    if (obj.Properties.ContainsKey("Text")) {
                        Texts.Add(obj.Properties["Text"]);
                        TextPositions.Add(new Vector2(obj.Position.X, obj.Position.Y));
                        if (obj.Properties.ContainsKey("Size")) {
                            TextSizes.Add(float.Parse(obj.Properties["Size"]));
                        }
                        else {
                            TextSizes.Add(2.0f);
                        }
                    }
                }
            }

            ComputeMap(_mapName);

            PrecomputeAllNPCPaths();
        }

        private void PrecomputeAllNPCPaths()
        {
            NPCTargets = new List<Point>();
            for (int x = 0; x < NumSquaresX; x++)
            {
                for (int y = 0; y < NumSquaresY; y++)
                {
                    if (Map[y, x] is InteractiveBuilding)
                    {
                        NPCTargets.Add(new Point(x, y));
                    }
                }
            }

        }

        // private void ComputeNPCTargets(int startX, int startY)
        // {
        //     var start = new Point(startX, startY);
        //
        //     // BFS from start location
        //     var targets = new List<Point>();
        //
        //     bool[,] visited = new bool[Map.GetLength(0), Map.GetLength(1)];
        //     var queue = new Queue<Point>();
        //     int distance = 0;
        //     int[,] distances = new int[Map.GetLength(0), Map.GetLength(1)];
        //     Point[,] previousPoints = new Point[Map.GetLength(0), Map.GetLength(1)];
        //
        //     queue.Enqueue(start);
        //
        //     while (queue.Count != 0)
        //     {
        //         var nextQueue = new Queue<Point>();
        //
        //         while (queue.Count != 0)
        //         {
        //             var current = queue.Dequeue();
        //
        //             int currX = current.X;
        //             int currY = current.Y;
        //             
        //             visited[currY, currX] = true;
        //             distances[currY, currX] = distance;
        //             _targets[currY, currX] = ref targets;
        //
        //             // Check if the current building is interactive
        //             if (Map[currY, currX] is InteractiveBuilding)
        //             {
        //                 targets.Add(current);
        //             }
        //
        //             if (Map[currY, currX].Solid)
        //             {
        //                 continue;
        //             }
        //
        //             for (int deltaX = -1; deltaX <= 1; deltaX++) 
        //             {
        //                 for (int deltaY = -1; deltaY <= 1; deltaY++)
        //                 {
        //                     if (Math.Abs(deltaX) + Math.Abs(deltaY) != 1)
        //                     {
        //                         continue;
        //                     }
        //
        //                     var newX = currX + deltaX;
        //                     var newY = currY + deltaY;
        //
        //                     if (
        //                         newX >= Map.GetLength(1) ||
        //                         newX < 0 ||
        //                         newY >= Map.GetLength(0) ||
        //                         newY < 0 ||
        //                         visited[newY, newX]
        //                     )
        //                     {
        //                         continue;
        //                     }
        //
        //                     var newPoint = new Point(newX, newY);
        //                     nextQueue.Enqueue(newPoint);
        //                     previousPoints[newY, newX] = current;
        //                 }
        //             }
        //         }
        //
        //         queue = nextQueue;
        //         distance++;
        //     }
        // }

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

            UpdateNPCs(gameTime);
            UpdatePowerups(gameTime);
            UpdateDropped(gameTime);
            IntroHighlightManager.Update(gameTime);
            AnimationManager.GenerateMapAnimation(Map, gameTime);
            AnimationManager.UpdateAnimations(gameTime);
        }

        public void UpdateTitleScreen(GameTime gameTime)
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
            
            UpdateNPCs(gameTime);
            //UpdatePowerups(gameTime);
            //UpdateDropped(gameTime);
            //IntroHighlightManager.Update(gameTime);
            AnimationManager.GenerateMapAnimation(Map, gameTime);
            AnimationManager.UpdateAnimations(gameTime);
        }

        private void UpdateNPCs(GameTime gameTime)
        {
            // Update NPCs
            for (int i = 0; i < NumNPCs; i++)
            {
                if (NPCs[i] != null)
                {
                    NPCs[i].Update(gameTime);
                }
            }

        }

        private void UpdatePowerups(GameTime gameTime)
        {
            var config = ConfigurationManager.GetConfig();
            
            // Manage power-ups: remove despawned power-ups, add new power-ups
            PowerUpsToCollect.RemoveAll(p => p.CurrentState == PowerUpToCollect.State.Despawned || p.CurrentState == PowerUpToCollect.State.Collected);
            if (PowerUpsToCollect.Count < config.PowerUp.MaxPowerUpsOnMap && !_game.GameState.IsTutorial())
            {
                Random random = new Random();

                if (random.NextDouble() < config.PowerUp.SpawnsPerSecond * gameTime.ElapsedGameTime.TotalSeconds)
                {
                    PowerUpsToCollect.Add(new PowerUpToCollect(Map, gameTime));
                }
            }

            // Update power-ups
            foreach (PowerUpToCollect powerUp in PowerUpsToCollect)
            {
                powerUp.Update(gameTime);
            }

            // Update fixed power-ups
            var newFixedPowerUps = new List<PowerUpToCollect>();
            foreach (PowerUpToCollect powerUp in FixedPowerUps)
            {
                if (powerUp.CurrentState != PowerUpToCollect.State.OnFloor)
                {
                    // Replace powerup
                    var newPowerUp = new PowerUpToCollect(Map, gameTime, powerUp.Location, powerUp.PowerUp);
                    newFixedPowerUps.Add(newPowerUp);
                    PowerUpsToCollect.Add(newPowerUp);
                }
            }
            FixedPowerUps.UnionWith(newFixedPowerUps); 

            // Remove collected or despawned fixed power-ups
            FixedPowerUps.RemoveWhere(p => p.CurrentState != PowerUpToCollect.State.OnFloor);
        }

        public void SetToMockOrderList()
        {
            if (Ship0 != null) {
                Ship0.SetOrderList(_mockOrderList);
            }
            if (Ship1 != null) {
                Ship1.SetOrderList(_mockOrderList);
            }
        }

        private void UpdateDropped(GameTime gameTime)
        {
            var config = ConfigurationManager.GetConfig();
            // Update dropped items
            foreach (DroppedItem droppedItem in DroppedItems)
            {
                droppedItem.Update(gameTime);
            }
            // Manage dropped items: remove despawned and picked up items
            DroppedItems.RemoveAll(d => d.CurrentState != DroppedItem.State.Present);
        }

        public void SetOrderList(Dictionary<Item, int> orderList)
        {
            _mockOrderList = orderList;
            if (MapName == "tutorial") {
                orderList = new Dictionary<Item, int> {
                    { Item.EmptyBarrel, 1 }
                };
            }
            if (Ship0 != null)
            {
                Ship0.SetOrderList(orderList);
            }
            if (Ship1 != null)
            {
                Ship1.SetOrderList(orderList);
            }
            if (!MapName.StartsWith("tutorial") && !MapName.StartsWith("lobby")) {
                UpdateIntroHighlightOrderListLocations();
                IntroHighlightManager.Start();
            }
        }
        /**
         * Draw the map and all the buildings on it.
         * @param gameTime The game time.
         */
        public void DrawMap(GameTime gameTime)
        {
            _tiledMapRenderer.Draw(Camera.GetViewMatrix());
        }

        public void Draw(GameTime gameTime)
        {
            // Draw buildings
            for (int i = 0; i < Map.GetLength(0); i++)
            {
                for (int j = 0; j < Map.GetLength(1); j++)
                {
                    Map[i, j].Draw(gameTime, SpriteBatch, drawFlags: _game.GameState != GameState.MainMenu && _game.GameState != GameState.Paused);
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

            AnimationManager.DrawAnimations(SpriteBatch, gameTime);

            for (int i = 0; i < Texts.Count; i++) {
                SpriteBatch.DrawString(Art.Font, Texts[i], TextPositions[i], Color.Black, TextSizes[i], layer: LayerManager.GetEmbeddedMapTextLayer());
            }

            DrawPowerups(gameTime);
            DrawDropped(gameTime);
        }

        public void DrawPowerups(GameTime gameTime)
        {
            // Draw power-ups
            foreach (PowerUpToCollect powerUp in PowerUpsToCollect)
            {
                powerUp.Draw(gameTime, SpriteBatch);
            }
        }
        public void DrawDropped(GameTime gameTime)
        {
            // Draw dropped items
            foreach (DroppedItem droppedItem in DroppedItems)
            {
                droppedItem.Draw(SpriteBatch);
            }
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
            foreach (var tile in buildingLayer.Tiles)
            {
                int x = tile.X;
                int y = tile.Y;
                var gid = tile.GlobalIdentifier;

                if (Map[y, x] != null)
                {
                    // Building already exists
                    continue;
                }

                if (gid == 0)
                {
                    // Empty tile
                    continue;
                }

                var properties = PropertyMap[gid];

                // Get tile name
                if (!properties.ContainsKey("Name"))
                {
                    System.Console.WriteLine("WARNING: No property \"Name\" for tile at " + x + ", " + y);
                    continue;
                }
                var tileName = properties["Name"].value;

                // Get width and height
                var width = GetBuildingPropertyOrDefault(gid, "Width", 1);
                var height = GetBuildingPropertyOrDefault(gid, "Height", 1);

                // y -= height - 1; // The y coordinate is the bottom left corner of the building

                // Get buliding
                Building building = null;
                switch (tileName)
                {
                    case "cooper":
                        building = new Workshop(_game, x, y, width, height, WorkshopConfigManager.GetConfig(WorkshopType.Cooper), this);
                        break;
                    case "well":
                        building = new Workshop(_game, x, y, width, height, WorkshopConfigManager.GetConfig(WorkshopType.Well), this);
                        break;
                    case "smith":
                        building = new Workshop(_game, x, y, width, height, WorkshopConfigManager.GetConfig(WorkshopType.Smith), this);
                        break;
                    case "carpenter":
                        building = new Workshop(_game, x, y, width, height, WorkshopConfigManager.GetConfig(WorkshopType.Carpenter), this);
                        break;
                    case "market":
                        building = new Workshop(_game, x, y, width, height, WorkshopConfigManager.GetConfig(WorkshopType.Market), this);
                        break;
                    case "fishing_shop":
                        building = new Workshop(_game, x, y, width, height, WorkshopConfigManager.GetConfig(WorkshopType.FishingShop), this);
                        break;
                    case "anchor_smith":
                        building = new Workshop(_game, x, y, width, height, WorkshopConfigManager.GetConfig(WorkshopType.AnchorSmith), this);
                        break;
                    case "brewery":
                        building = new Workshop(_game, x, y, width, height, WorkshopConfigManager.GetConfig(WorkshopType.Brewery), this);
                        break;
                    case "mine":
                        building = new ItemSourceBuilding(_game, x, y, width, height, Item.Iron);
                        break;
                    case "forest":
                        building = new ItemSourceBuilding(_game, x, y, width, height, Item.Wood);
                        break;
                    case "rope_maker":
                        building = new ItemSourceBuilding(_game, x, y, width, height, Item.Rope);
                        break;
                    case "lobby_dark":
                        building = new LobbyShip(_game, x, y, width, height, _game.Team0);
                        break;
                    case "ship_dark":
                        Ship shipDark = new Ship(_game, x, y, width, height, 0, mapName);
                        building = shipDark;
                        Ship0 = shipDark;
                        break;
                    case "lobby_light":
                        building = new LobbyShip(_game, x, y, width, height, _game.Team1);
                        break;
                    case "ship_light":
                        Ship shipLight = new Ship(_game, x, y, width, height, 1, mapName);
                        building = shipLight;
                        Ship1 = shipLight;
                        break;
                    case "tutorial":
                        building = new TutorialBuilding(_game, x, y, width, height);
                        break;
                    case "bottle-workshop-tutorial":
                        building = new TutorialBottleBuilding(_game, x, y, width, height, BottleType.Workshop);
                        break;
                    case "bottle-powerup-tutorial":
                        building = new TutorialBottleBuilding(_game, x, y, width, height, BottleType.Powerup);
                        break;
                    case "bottle-full-tutorial":
                        building = new TutorialBottleBuilding(_game, x, y, width, height, BottleType.Full);
                        break;
                    case "changing_room":
                        building = new ChangingRoom(_game, x, y, width, height);
                        break;
                    default:
                        System.Console.WriteLine("WARNING: Unknown building type: " + tileName);
                        break;
                }

                AddBuildingToMap(building, x, y, width, height);
            }

            // Go through generic buildings layer
            var genericBuildingsLayer = _tiledMap.GetLayer<TiledMapTileLayer>("generic-buildings");
            foreach (var tile in genericBuildingsLayer.Tiles)
            {
                var x = (int)tile.X;
                var y = (int)tile.Y;
                var gid = tile.GlobalIdentifier;

                if (Map[y, x] != null)
                {
                    // Building already exists
                    continue;
                }

                if (gid == 0)
                {
                    // Empty tile
                    continue;
                }

                var width = GetBuildingPropertyOrDefault(gid, "Width", 1);
                var height = GetBuildingPropertyOrDefault(gid, "Height", 1);
            
                y -= height - 1; // The y coordinate is the bottom left corner of the building

                var localId = gid - _firstGIDs["generic-buildings"];
                var columnCount = _tileSetCollumnCounts["generic-buildings"];

                var building = new GenericBuilding(_game, x, y, localId % columnCount, localId / columnCount);

                AddBuildingToMap(building, x, y, width, height);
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

                var properties = PropertyMap[gid];
                if (!properties.ContainsKey("Name"))
                {
                    System.Console.WriteLine("WARNING: No name property for tile at " + x + ", " + y);
                    continue;
                }

                var tileName = PropertyMap[gid]["Name"].value;
                switch (tileName)
                {
                    case "pier":
                        Map[y, x] = new Path(_game, x, y, 1, 1);
                        break;
                    case "water":
                        Map[y, x] = new Water(_game, x, y, 1, 1);
                        break;
                    case "sand":
                        Map[y, x] = new Path(_game, x, y, 1, 1);
                        break;
                    case "grass":
                        Map[y, x] = new Path(_game, x, y, 1, 1);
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

        private void AddBuildingToMap(Building building, int x, int y, int width, int height)
        {
            // The x and y coordinates are the bottom left corner of the building
            for (int deltaX = 0; deltaX < width; deltaX++)
            {
                for (int deltaY = 0; deltaY < height; deltaY++)
                {
                    Map[y + deltaY, x + deltaX] = building;
                }
            }
        }

        private T GetBuildingPropertyOrDefault<T>(int gid, string propertyName, T defaultValue)
        {
            if (PropertyMap.ContainsKey(gid) && PropertyMap[gid].ContainsKey(propertyName))
            {
                var property = PropertyMap[gid][propertyName];
                return (T)Convert.ChangeType(property.value, typeof(T));
            }
            return defaultValue;
        }

        /**
         * Call this function before players start to use this map.
         */
        public void ActivateMap(GameTime gameTime)
        {
            _game.World.Clear();

            // Add world boundary
            _game.World.CreateEdge(
                new Physics.Vector2(0.5f, 0),
                new Physics.Vector2(0.5f, Map.GetLength(0))
            ); // Left edge
            _game.World.CreateEdge(
                new Physics.Vector2(Map.GetLength(1) - 0.5f, 0),
                new Physics.Vector2(Map.GetLength(1) - 0.5f, Map.GetLength(0))
            ); // Right edge
            _game.World.CreateEdge(
                new Physics.Vector2(0, Map.GetLength(0) - 0.5f),
                new Physics.Vector2(Map.GetLength(1), Map.GetLength(0) - 0.5f)
            ); // Bottom edge
            _game.World.CreateEdge(
                new Physics.Vector2(0, 0.5f),
                new Physics.Vector2(Map.GetLength(1), 0.5f)
            ); // Top edge

            DroppedItems.Clear();
            FixedPowerUps.Clear();
            PowerUpsToCollect.Clear();

            int indexLight = 0;
            int indexDark = 0;

            for (int i = 0; i < _game.Players.Length; i++)
            {
                var player = _game.Players[i];
                
                Vector2 location;
                if (player.Team.IsDarkTeam) {
                    location = SpawnLocationsDark[indexDark++];
                }
                else
                {
                    location = SpawnLocationsLight[indexLight++];
                }

                _game.Players[i].AddToWorld(location / Constants.TileSize);
            }

            // Place players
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

            for (int i = 0; i < NumNPCs; i++)
            {
                NPCs[i] = new NPC(_game, Map);
                NPCs[i].AddToWorld(FindNPCSpawnLocation());
            }

            // Add fixed powerups
            for (int i = 0; i < FixedPowerupLocations.Count; i++)
            {
                var location = FixedPowerupLocations[i];
                var powerUp = new PowerUpToCollect(Map, gameTime, location, FixedPowerupTypes[i]);
                FixedPowerUps.Add(powerUp);
                PowerUpsToCollect.Add(powerUp);
            }

            CollisionLoader.LoadCollisions();

            // Add orderlist items to the highlight manager
            if (!MapName.StartsWith("tutorial") && !MapName.StartsWith("lobby")) {
                UpdateIntroHighlightOrderListLocations();
                IntroHighlightManager.Start();
            }
        }

        public void DeactivateMap()
        {
            _game.World.Clear();
        }

        public void UpdateIntroHighlightOrderListLocations()
        {
            IntroHighlightManager.Reset();
            
            int itemWidth = ConfigurationManager.GetConfig().UI.ItemIconSize;
            int itemHeight = itemWidth;
            int drawWidth = itemWidth * 2;
            int drawHeight = itemHeight * 2;
            float fontScale = ConfigurationManager.GetConfig().UI.ItemFontScale;
            Vector2 orderListOffset = new Vector2(Art.Font.MeasureString("P#").X * fontScale + itemWidth * 2.5f, itemHeight);
            if (Ship0 != null) {
                int itemX = (int)OrderListLocations[0].X + (int)orderListOffset.X;
                int itemY = (int)OrderListLocations[0].Y + (int)orderListOffset.Y;
                itemX -= drawWidth / 2;
                itemY -= drawHeight / 2;
                var orderList = new List<Item>(Ship0.OrderList.Keys);
                for (int i = 0; i < orderList.Count; i++) {
                    IntroHighlightManager.AddRectangle(new Rectangle(itemX, itemY, drawWidth, drawHeight), i);
                    itemX += itemWidth;

                    var workshop = WorkshopConfigManager.GetWorkshopTypeFromItem(orderList[i]);
                    var workshopConfig = WorkshopConfigManager.GetConfig(workshop);
                    int workshopWidth = workshopConfig.Width * Constants.TileSize;
                    int workshopHeight = workshopConfig.Height * Constants.TileSize;
                    if (WorkshopLocations.ContainsKey(workshop)) {
                        foreach (var location in WorkshopLocations[workshop]) {
                            IntroHighlightManager.AddRectangle(new Rectangle(
                                (int)location.X * Constants.TileSize - Constants.TileSize, 
                                (int)location.Y * Constants.TileSize - Constants.TileSize, 
                                workshopWidth + 2 * Constants.TileSize, 
                                workshopHeight + 2 * Constants.TileSize
                                ), 
                                i
                            );
                        }
                    }
                }
            }
            if (Ship1 != null) {
                int itemX = (int)OrderListLocations[1].X + (int)orderListOffset.X;
                int itemY = (int)OrderListLocations[1].Y + (int)orderListOffset.Y;
                itemX -= drawWidth / 2;
                itemY -= drawHeight / 2;
                for (int i = 0; i < Ship1.OrderList.Count; i++) {
                    IntroHighlightManager.AddRectangle(new Rectangle(itemX, itemY, drawWidth, drawHeight), i);
                    itemX += itemWidth;
                }
            }
        }

        public Vector2 FindNPCSpawnLocation()
        {
            Random random = new Random();

            int x = random.Next(NumSquaresX);
            int y = random.Next(NumSquaresY);

            while (
                Map[y, x].Solid ||
                x == 0 ||
                x == NumSquaresX - 1 ||
                y == 0 ||
                y == NumSquaresY - 1
            )
            {
                x = random.Next(NumSquaresX);
                y = random.Next(NumSquaresY);
            }

            return new Vector2(x, y);
        }
    }
}

