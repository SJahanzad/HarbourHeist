using Microsoft.Xna.Framework;

namespace GameLab
{
    /**
     * Represents an item that has been dropped by a player
     * and is now lying on the ground.
     */
    public class DroppedItem
    {
        public enum State
        {
            Present,
            PickedUp,
            Despawned
        }

        public DroppedItem(Vector2 position, Item item, GameTime gameTime)
        {
            Position = position;
            Item = item;

            var config = ConfigurationManager.GetConfig();
            var currentTime = (float)gameTime.TotalGameTime.TotalSeconds;
            _despawnTime = currentTime + config.DroppedItem.DespawnTime;
        }

        public Vector2 Position { get; }
        public Item Item { get; }
        public State CurrentState { get; private set; } = State.Present;

        private float _despawnTime;

        public void Draw(SpriteBatchWrapper spriteBatch)
        {
            if (CurrentState == State.PickedUp || CurrentState == State.Despawned)
            {
                return;
            }

            var texture = Utils.GetItemTexture(Item);
            var config = ConfigurationManager.GetConfig();

            spriteBatch.DrawCenter(
                Utils.GetItemTexture(Item),
                Position,
                Color.White,
                config.DroppedItem.TextureScale
            );
        }

        public void Update(GameTime gameTime)
        {
            if (CurrentState == State.PickedUp || CurrentState == State.Despawned)
            {
                return;
            }

            // Despawn the item after a certain time
            var currentTime = (float)gameTime.TotalGameTime.TotalSeconds;
            if (currentTime > _despawnTime)
            {
                CurrentState = State.Despawned;
            }
        }

        public bool Collect()
        {
            if (CurrentState == State.PickedUp || CurrentState == State.Despawned)
            {
                return false;
            }

            CurrentState = State.PickedUp;
            return true;
        }
    }
}
