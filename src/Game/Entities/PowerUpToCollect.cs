using System;
using System.Collections.Generic;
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
        private Dictionary<PowerUp, double> _powerUpProbabilities { get; set; } = new();


        // Constructor
        public PowerUpToCollect(Building[,] Map, GameTime gameTime, Vector2? location=null, PowerUp? powerupType=null)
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
            AnimatedSprite = new AnimatedSprite(Art.PowerUpToCollect, "default");
            
            if (powerupType == null || powerupType == PowerUp.None) {
                PowerUp = GetRandomPowerup();
            } else {
                PowerUp = powerupType.Value;
            }
            //PowerUp = PowerUp.InventoryUnion;
        }  

        public void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            spriteBatch.DrawAnimated(
                AnimatedSprite, 
                Location - new Vector2(Constants.TileSize / 2, Constants.TileSize / 2),
                layer: LayerManager.GetEntityLayer(Location + Vector2.UnitY * Constants.TileSize / 2) 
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
            if(CurrentState == State.OpenAnimation && gameTime.TotalGameTime.TotalSeconds - StartOpenAnimationTime > 0.5f)
            {
                CurrentState = State.Collected;
            }
            AnimatedSprite.Update(gameTime);
        }

        public PowerUp Collect(GameTime gameTime)
        {
            CurrentState = State.OpenAnimation;
            StartOpenAnimationTime = (float) gameTime.TotalGameTime.TotalSeconds;
            AnimatedSprite.SetAnimation("open");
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
            if (_powerUpProbabilities.Count == 0) { // no need to compute it every time
                _powerUpProbabilities = new Dictionary<PowerUp, double>();
                foreach (KeyValuePair<PowerUp, double> powerup in config.PowerUp.Distribution)
                {
                    _powerUpProbabilities.Add(powerup.Key, powerup.Value);
                    totalProbability += powerup.Value;
                }
                // Normalize the probabilities
                foreach (KeyValuePair<PowerUp, double> powerup in _powerUpProbabilities)
                {
                    _powerUpProbabilities[powerup.Key] = powerup.Value / totalProbability;
                }
            }
            foreach (KeyValuePair<PowerUp, double> powerup in _powerUpProbabilities)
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
