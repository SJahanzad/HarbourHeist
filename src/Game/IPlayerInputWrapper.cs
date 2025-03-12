using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GameLab 
{
    public interface IPlayerInputWrapper
    {
        public void Update();

        public bool Connected { get; }

        public Vector2 MovementDirection { get; }

        public Vector2 LookDirection { get; }

        public bool DropOffPressed();

        public bool PickUpPressed();

        public void Vibrate();

        public bool DashPressed();

    }
}
