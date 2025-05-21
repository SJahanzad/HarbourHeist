using Microsoft.Xna.Framework;

namespace GameLab 
{
    public interface IPlayerInputWrapper
    {
        public void Update(GameTime gameTime);

        public bool Connected { get; }

        public Vector2 MovementDirection { get; }

        public void UpdateState(BotResponse botResponse);

        public Direction GetMovementDirection();

        public bool DropOffPressed();
        public bool DropOffDown();

        public bool PickUpPressed();
        public bool PickUpDown();

        public bool DashPressed();

        // Inventory
        public bool ShowInventory();
        public bool InventoryLeftPressed();
        public bool InventoryRightPressed();

        public bool ToggleJoinShipPressed();

        public bool UsePowerUpPressed();

        public void Rumble(GameTime gameTime, float duration);

        // Menu navigation
        public bool MenuUpPressed();
        public bool MenuDownPressed();
        public bool MenuSelectPressed();
        public bool MenuBackPressed();
        public bool MenuLeftPressed();
        public bool MenuRightPressed();

        // Intro 
        public bool SkipIntroPressed();
    }
}
