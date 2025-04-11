using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class PowerUpToCollect
    {
        public enum State
        {
            OnFloor,
            Collected,
            Despawned
        }

        // Current state 
        public State CurrentState { get; set; }

        // Location on map
        public Vector2 Location { get; }

        // When the power-up appeared
        private float _spawnTime;

        // Type of power-up
        public PowerUp PowerUp { get; private set; }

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
            
            // Get random PowerUp according to the defined distribution
            PowerUp = GetRandomPowerup();
            // previous code:
            // var numPowerUps = System.Enum.GetValues(typeof(PowerUp)).Length;
            // PowerUp = (PowerUp) random.Next(numPowerUps);
        }  

        // Draw method
        public void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            // Draw the power-up
            var texture = Art.PowerUpToCollect;
            spriteBatch.Draw(
                texture, 
                Location - new Vector2(texture.Width / 2, texture.Height / 2),
                Color.White
            );
        }

        // Update method
        public void Update(GameTime gameTime)
        {
            var config = ConfigurationManager.GetConfig();

            // Check if the power-up should despawn
            if (gameTime.TotalGameTime.TotalSeconds - _spawnTime > config.PowerUp.DespawnTime)
            {
                CurrentState = State.Despawned;
            }
        }

        // Collect method
        public PowerUp Collect()
        {
            CurrentState = State.Collected;
            return PowerUp;
        }

        public PowerUp GetRandomPowerup() // Assumes the probability distribution is valid, i.e. sum = 1
        {
            var config = ConfigurationManager.GetConfig();


            // Generate a random number between 0 and 1
            Random rand = new Random();
            double randomValue = rand.NextDouble();

            // Compute the cumulative probability
            double cumulativeProbability = 0.0;
            double totalProbability = 0;

            foreach (KeyValuePair<PowerUp, double> powerup in config.PowerUp.Distribution)
            {
                cumulativeProbability += powerup.Value;
                // If the random number is less than the cumulative probability, return the corresponding value
                if (randomValue < cumulativeProbability)
                {
                    return powerup.Key;
                }
            }
            return PowerUp.Speed;
        }

    }
}