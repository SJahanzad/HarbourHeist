using Microsoft.Xna.Framework;

namespace GameLab 
{
    public interface IPlayerInputWrapper
    {
        public void Update(GameTime gameTime);

        public bool Connected { get; }

        public Vector2 MovementDirection { get; }

        public bool DropOffPressed();
        public bool DropOffDown();

        public bool PickUpPressed();
        public bool PickUpDown();

        public bool DashPressed();

        public bool InventoryLeftPressed();

        public bool InventoryRightPressed();

        public bool ToggleJoinShipPressed();

        public bool ActivatePowerUpPressed();

        public void Rumble(GameTime gameTime, float duration);
    }
}
