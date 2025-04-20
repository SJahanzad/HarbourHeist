    public class BotResponse {
        public bool Up;
        public bool Down;
        public bool Left;
        public bool Right;
        public bool Dash;
        public bool PickupItem;
        public bool DropItem;
        public bool UsePowerup;
        public bool InventoryLeft;
        public bool InventoryRight;

        public override string ToString()
        {
            return $"Movement: [{Up}, {Down}, {Left}, {Right}], Inventory: {InventoryLeft}, {InventoryRight}, \n Item: [{PickupItem}, {DropItem}], Dash {Dash}, Powerup: {UsePowerup}";
        }
    }