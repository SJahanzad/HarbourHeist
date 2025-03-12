using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GameLab 
{
    public interface IPlayerInputWrapper
    {
        public void Update();

        public bool Connected { get; }

        public Vector2 MovementDirection { get; }

        public bool DropOffPressed();

        public bool PickUpPressed();

        public void Vibrate();

        public bool DashPressed();

        public bool InventoryLeftPressed();

        public bool InventoryRightPressed();
    }
}
