using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Collections;
namespace GameLab
{
    /**
     * Represents a team in the game.
     */
    public class Team
    {
        // Identifier of the team
        public int TeamNumber { get; }

        // Players in the team
        public List<Player> Players { get; }
        // ship storage is def in team
        public Bag<Item> BagItems { get; set; }

        public Color Color {
            get
            {
                return IsDarkTeam ? Color.Black : Color.White;
            }
        }

        public bool IsDarkTeam => TeamNumber == 0;
        
        /**
         * Constructor for the Team class.
         * @param teamNumber The identifier of the team.
         */
        public Team(int teamNumber)
        {
            // Ensure that the team number is either 0 or 1
            Debug.Assert(teamNumber == 0 || teamNumber == 1);
            TeamNumber = teamNumber;

            // Intialise player list
            Players = new List<Player>();
            BagItems = new Bag<Item>();
        }

        /**
         * Adds a player to the team.
         * @param player The player to add to the team.
         */
        public void AddPlayer(Player player)
        {
            // Add the player to the team
            Players.Add(player);
        }

        /**
         * Removes a player from the team.
         * @param player The player to add to the team.
         */
        public void RemovePlayer(Player player)
        {
            // Add the player to the team
            Players.Remove(player);
        }


        public void AddBagItem(Item item)
        {
            // implemet check if needed
            BagItems.Add(item);
            // Add the player to the team
            
        }
        /**
         * Equals method for the Team class.
         * @param obj The object to compare to.
         * @return True if the objects are equal, false otherwise.
         */
        public override bool Equals(object obj)
        {
            // Check if the object is null
            if (obj == null)
            {
                return false;
            }

            // Check if the object is the same type
            if (obj.GetType() != GetType())
            {
                return false;
            }

            // Cast the object to a Team
            Team other = (Team)obj;

            // Check if the team numbers are equal
            return TeamNumber == other.TeamNumber;
        }

        /**
         * GetHashCode method for the Team class.
         * @return The hash code of the team.
         */
        public override int GetHashCode()
        {
            return TeamNumber;
        }

        /**
         * Get other team mate.
         */
        public Player GetTeamMate(Player player)
        {
            foreach (Player p in Players)
            {
                if (p != player)
                {
                    return p;
                }
            }
            return null;

        }

    }
}
