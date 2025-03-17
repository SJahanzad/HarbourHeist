using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class MapCreator
    {
        public static Building[,] CreateMap(GameLabGame game)
        {
            Building[,] map = new Building[game.MapHeight, game.MapWidth - 1];
            Random random = new Random();

            for (int y = 0; y < game.MapHeight; y++)
            {
                for (int x = 0; x < game.MapWidth - 1; x++)
                {
                    // generate random building
                    int buildingType = random.Next(0, 100);
                    if (buildingType < 1) {
                        map[y, x] = new Workshop(game, x, y, WorkshopConfigManager.GetConfig(WorkshopType.Cooper));
                    } else if (buildingType < 4) {
                        map[y, x] = new ItemSourceBuilding(game, x, y, 1, 1, Item.Iron);
                    } else if (buildingType < 7) {
                        map[y, x] = new ItemSourceBuilding(game, x, y, 1, 1, Item.Wood);
                    } else if (buildingType < 30) {
                        map[y, x] = new Water(game, x, y, 1, 1);
                    } else {
                        map[y, x] = new Path(game, x, y, 1, 1);
                    }
                }
            }
            return map;
        }
    }
}