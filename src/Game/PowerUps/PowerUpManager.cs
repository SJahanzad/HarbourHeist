using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    /**
     * Class to manage the power-ups a player has.
     * Keeps track of power-up duration/uses. This does not 
     * handle the actual power-up effects. This is handled
     * in the Player class.
     */
    public class PowerUpManager
    {
        public PowerUp? CollectedPowerUp { get; private set; }
        public SpeedAnimation Animation { get; set; }

        // Used to track time-based power-ups (e.g. speed)
        private float _powerUpActivationTime;
        public float PickUpTime { get; set; }

        // Used to track the number of uses of a power-up (e.g. inventory union)
        public float PowerUpUsesLeft { get; set; }

        // Used for dynamically drawing powerup
        public float PercentRemaining { get; set; }

        // Track whether the collected power-up is active
        // Time-based power-ups are active for a set duration
        // that starts when the player activates the power-up.
        // Uses-based power-ups are active until the player
        // uses up all the uses.
        public bool HaveActivePowerUp { get; private set; }

        public PowerUp? ActivePowerUp
        {
            get
            {
                if (HaveActivePowerUp)
                {
                    return CollectedPowerUp;
                }
                else
                {
                    return null;
                }
            }
        }

        public PowerUpManager()
        {
            CollectedPowerUp = null;
            HaveActivePowerUp = false;
        }

        /**
         * Update the power-up manager.
         * This should be called in the player's update method.
         */
        public void Update(GameTime gameTime)
        {
            if (CollectedPowerUp == null)
            {
                return;
            }

            var currentTime = (float)gameTime.TotalGameTime.TotalSeconds;
            var config = ConfigurationManager.GetConfig();

            // Handle time-based power-ups
            if (HaveActivePowerUp && PowerUpInfos.IsTimeBased(CollectedPowerUp.Value))
            {
                var effectDuration = PowerUpInfos.GetEffectDuration(CollectedPowerUp.Value);

                PercentRemaining = 1 - ((currentTime - _powerUpActivationTime) / effectDuration);

                // Check if the power-up has expired 
                if (currentTime - _powerUpActivationTime > effectDuration)
                {
                    RemovePowerUp();
                }
                
                Console.WriteLine(PercentRemaining);
            }
        }

        /**
         * Activate/use the collected power-up.
         */
        public PowerUp? UsePowerUp(GameTime gameTime)
        {
            if (CollectedPowerUp == null)
            {
                return null;
            }

            var currentTime = (float)gameTime.TotalGameTime.TotalSeconds;

            if (PowerUpInfos.IsTimeBased(CollectedPowerUp.Value))
            {
                if (!HaveActivePowerUp)
                {
                    // Activate the power-up
                    _powerUpActivationTime = currentTime;
                    HaveActivePowerUp = true;

                    Animation.Start();

                    return CollectedPowerUp;
                }
                else
                {
                    // Power-up is already active
                    return null;
                }
            }

            if (PowerUpInfos.IsUsesBased(CollectedPowerUp.Value))
            {
                // Assumption: _powerUpUsesLeft > 0 
                PowerUpUsesLeft--;
                var result = CollectedPowerUp;

                PercentRemaining = PowerUpUsesLeft / PowerUpInfos.GetNumberOfUses(CollectedPowerUp.Value);

                if (PowerUpUsesLeft <= 0)
                {
                    Debug.Assert(PowerUpUsesLeft == 0);

                    // Power-up has been used up
                    RemovePowerUp();
                }
                
                return result;
            }

            return null;
        }

        // Remove the powerup
        public void RemovePowerUp()
        {
            HaveActivePowerUp = false;
            CollectedPowerUp = null;
            Animation.Stop();
        }

        /**
         * Returns whether the player can collect a power-up.
         */
        public bool CanCollectPowerUp() { 
            return CollectedPowerUp == null; 
        }

        /**
         * Collects a power-up.
         * Returns whether the power-up was collected.
         */
        public bool CollectPowerUp(PowerUp powerUp, GameTime gameTime)
        {
            if (CollectedPowerUp == null)
            {
                CollectedPowerUp = powerUp;
                PickUpTime = (float) gameTime.TotalGameTime.TotalSeconds;

                if (PowerUpInfos.IsUsesBased(powerUp))
                {
                    PowerUpUsesLeft = PowerUpInfos.GetNumberOfUses(powerUp);
                }

                PercentRemaining = 1f;

                return true;
            }
            return false;
        }
    }
}
