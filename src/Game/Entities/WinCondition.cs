using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using MonoGame.Extended.Collections;

namespace GameLab
{

    public class WinCondition
    {   
        public Bag<Item> winList { get; }
        public Team TeamWins { get; set; }
        public bool winner { get; set; }
        public WinCondition()
        {
            Random random = new Random();
            int numberItems = random.Next(2, 5);
            winList = new Bag<Item>();
            for (int i = 0; i < numberItems; i++)
            {
                int itemsRand= random.Next(0, 3);
                if (itemsRand == 0)
                {
                    winList.Add(Item.Iron); 
                }
                if (itemsRand == 1)
                {
                    winList.Add( Item.Wood);
                }
                if (itemsRand == 2)
                {
                    winList.Add(Item.Barrel);
                }
            }
        }

        public bool checkWin(Team team)
        {
            //needs to be changed 
            if (winList.Intersect(team.BagItems).Equals(winList))
            {
                TeamWins = team;
                winner = true;
                return true;
            }

            return false;
        }
        public bool win()
        {
            return winner;
        }
        public Team winTeam()
        {
            return TeamWins;
        }
    }
}