using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class PowerUpToCollect
    {
        public enum State
        {
            OnFloor,
            Collected,
            OpenAnimation,
            Despawned
        }
        // Current state 
        public State CurrentState { get; set; }
        private float StartOpenAnimationTime { get; set; }

        // Location on map
        public Vector2 Location { get; }

        // When the power-up appeared
        private float _spawnTime;

        // Type of power-up
        public PowerUp PowerUp { get; private set; }
        private AnimatedSprite AnimatedSprite { get; set; }

        // Constructor
        public PowerUpToCollect(Building[,] Map, GameTime gameTime, Vector2? location=null)
        {
            CurrentState = State.OnFloor;
            _spawnTime = (float) gameTime.TotalGameTime.TotalSeconds;

            Random random = new Random();
            if (location == null) {
                // Generate random location
                var squareY = random.Next(Map.GetLength(0));
                var squareX = random.Next(Map.GetLength(1));

                while (!(Map[squareY, squareX] is Path))
                {
                    squareY = random.Next(Map.GetLength(0));
                    squareX = random.Next(Map.GetLength(1));
                }
                Location = new Vector2(
                    squareX * Constants.TileSize + Constants.TileSize / 2,
                    squareY * Constants.TileSize + Constants.TileSize / 2
                );
            } else {
                Location = location.Value;
            }
            
            // Pick random powerup
            var numPowerUps = System.Enum.GetValues(typeof(PowerUp)).Length;
            PowerUp = (PowerUp) random.Next(numPowerUps);

            AnimatedSprite = new AnimatedSprite(Art.PowerUpToCollect, "default");
        }  

        public void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            spriteBatch.DrawAnimated(
                AnimatedSprite, 
                Location - new Vector2(Constants.TileSize / 2, Constants.TileSize / 2),
                new Vector2(0.5f, 0.5f),
                Color.White
            );
        }

        public void Update(GameTime gameTime)
        {
            var config = ConfigurationManager.GetConfig();

            // Check if the power-up should despawn
            if (gameTime.TotalGameTime.TotalSeconds - _spawnTime > config.PowerUp.DespawnTime)
            {
                CurrentState = State.Despawned;
            }

            // Stop drawing chest once it's opened
            if(CurrentState == State.OpenAnimation && gameTime.TotalGameTime.TotalSeconds - StartOpenAnimationTime > 2.0f)
            {
                CurrentState = State.Collected;
            }

            AnimatedSprite.Update(gameTime);
        }

        // Collect method
        public PowerUp Collect(GameTime gameTime)
        {
            CurrentState = State.OpenAnimation;
            StartOpenAnimationTime = (float) gameTime.TotalGameTime.TotalSeconds;
            AnimatedSprite.SetAnimation("open");
            return PowerUp;
        }
    }
}
