namespace GameLab
{
    public class BotState
    { 
        // Game Info
        public int[] OrderList; //e.g. [1,1,3,2]

        // Player Info:
        public float X;
        public float Y;
        public float VelocityX;
        public float VelocityY;
        public int[] Items;
        public int SelectedItem;
        public int PowerupInventory;
        public int ActivePowerup;
        public float DashReload;

        //Map Info:
        public float[] ShopDistances;
        public float ShipDistance;
        public float[] PowerUpDistances;
        public float[] DroppedItemDistances; // do not model which ones currently

        // Teammate:
        public float TeammateX;
        public float TeammateY;
        public float TeammateVelocityX;
        public float TeammateVelocityY;
        public int[] TeammateItems;
    }
}