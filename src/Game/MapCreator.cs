using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class MapCreator
    {
        public static Building[,] CreateMap(GameLabGame game)
        {
            Building[,] map = new Building[game.MapHeight, game.MapWidth];
            Random random = new Random();

            for (int y = 0; y < game.MapHeight; y++)
            {
                for (int x = 0; x < game.MapWidth; x++)
                {
                    // generate random building
                    int buildingType = random.Next(0, 100);
                    if (buildingType < 1) {
                        map[y, x] = new Workshop(game, x, y, WorkshopConfigManager.GetConfig(WorkshopType.Cooper));
                    } else if (buildingType < 4) {
                        map[y, x] = new ItemSourceBuilding(game, x, y, 1, 1, Item.Iron);
                    } else if (buildingType < 7) {
                        map[y, x] = new ItemSourceBuilding(game, x, y, 1, 1, Item.Wood);
                    } else {
                        map[y, x] = new Path(game, x, y, 1, 1);
                    }
                }
            }
            return map;
        }

        public static Building[,] CreateLobbyMap(GameLabGame game)
        {
            Building[,] map = new Building[game.MapHeight, game.MapWidth];
            Random random = new Random();

            for (int y = 0; y < game.MapHeight; y++)
            {
                for (int x = 0; x < game.MapWidth; x++)
                {
                    map[y, x] = new Path(game, x, y, 1, 1);
                }
            }
            return map;
        }

        public static Building[,] CreateMap(GameLabGame game, int numSquaresX, int numSquaresY)
        {
            
            Building[,] map = CreateMap(game);

            for (int i = 0; i < numSquaresY; i++)
            {
                for (int j = 0; j < numSquaresX; j++)
                {
                    if (i == 0 && j == 1)
                    {
                        map[i, j] = new Workshop(game, j, i, WorkshopConfigManager.GetConfig(WorkshopType.Cooper));
                    }
                    else if (i == 0 && j == 2)
                    {
                        map[i, j] = new ItemSourceBuilding(game, j, i, 1, 1, Item.Wood);
                    }
                    else if (i == 0 && j == 3)
                    {
                        map[i, j] = new ItemSourceBuilding(game, j, i, 1, 1, Item.Iron);
                    }
                    else if (i == numSquaresY - 1 && j == numSquaresX - 1)
                    {
                        map[i, j] = new Ship(game, j, i, ConfigurationManager.GetConfig());
                    }
                }
            }

            return map;
        }
    }
}
