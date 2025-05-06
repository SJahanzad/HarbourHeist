using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Tiled;
using TiledCS;
using nkast.Aether.Physics2D.Dynamics;
using Physics = nkast.Aether.Physics2D.Common;
using System.Linq;

public class CollisionLoader
{
    private readonly World _world;
    private readonly float _tileSize;

    public Dictionary<int, TiledTileset> Tilesets { get; private set; }
    private TiledCS.TiledMap _map;

    public CollisionLoader(World world, float tileSize, TiledCS.TiledMap map)
    {
        _world = world;
        _tileSize = tileSize;
        _map = map;
        Tilesets = map.GetTiledTilesets("Content/map/");
    }

    public void LoadCollisions()
    {
        foreach (var layer in _map.Layers) {
            if (layer == null || layer.data == null)
                return;
            
            for (int tileIndex = 0; tileIndex < layer.data.Length; tileIndex++)
            {
                int gid = layer.data[tileIndex];
                if (gid == 0)
                    continue;

                int tileX = tileIndex % _map.Width;
                int tileY = tileIndex / _map.Width;
                var mapTileset = _map.GetTiledMapTileset(gid);
                if (mapTileset == null)
                    continue;
                    
                var tileset = Tilesets[mapTileset.firstgid];

                var tile = tileset.Tiles.Where(t => t.id == gid - mapTileset.firstgid).FirstOrDefault();
                if (tile == null)
                    continue;

                foreach (var tiledObject in tile.objects)
                {
                    // Convert object coordinates to world position
                    var position = new Physics.Vector2(
                        tiledObject.x / _tileSize + tileX,
                        tiledObject.y / _tileSize + tileY
                    );

                    Body body;

                    if (tiledObject.polygon != null)
                    {
                        var vertices = new List<Physics.Vertices>();
                        vertices.Add(new Physics.Vertices());
                        for (int i = 0; i < tiledObject.polygon.points.Length; i += 2)
                        {
                            float x = tiledObject.polygon.points[i] / _tileSize;
                            float y = tiledObject.polygon.points[i + 1] / _tileSize;
                            x += layer.offsetX / _tileSize;
                            y += layer.offsetY / _tileSize;
                            var vertexPosition = position + new Physics.Vector2(x, y);
                            vertices[vertices.Count - 1].Add(vertexPosition);
                        }
                        
                        body = _world.CreateCompoundPolygon(vertices, 1f);
                    }
                }
            }
        }
    }
}
