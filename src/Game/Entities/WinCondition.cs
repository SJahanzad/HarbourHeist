using System;
using System.Linq;
using MonoGame.Extended.Collections;

namespace GameLab
{

    public class WinCondition
    {   
        private Bag<Item> _orderList;

        public Team WinningTeam { get; private set; }

        public bool HaveWinner { get; private set; }

        public WinCondition()
        {
            Random random = new Random();
            int numberItems = random.Next(2, 5);
            _orderList = new Bag<Item>();

            var numItems = Enum.GetValues(typeof(Item)).Length; 

            for (int i = 0; i < numberItems; i++)
            {
                _orderList.Add((Item) random.Next(numItems));
            }
        }

        public bool CheckWin(Team team)
        {
            //needs to be changed
            if (_orderList.Intersect(team.BagItems).Equals(_orderList))
            {
                WinningTeam = team;
                HaveWinner = true;
                return true;
            }

            return false;
        }
    }
}
