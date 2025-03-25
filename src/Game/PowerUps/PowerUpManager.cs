using System.Diagnostics;
using Microsoft.Xna.Framework;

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

        // Used to track time-based power-ups (e.g. speed)
        private float _powerUpActivationTime;

        // Used to track the number of uses of a power-up (e.g. inventory union)
        private float _powerUpUsesLeft;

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
            if (HaveActivePowerUp && IsTimeBased(CollectedPowerUp.Value))
            {
                // Check if the power-up has expired 
                if (currentTime - _powerUpActivationTime > GetEffectDuration(CollectedPowerUp.Value))
                {
                    HaveActivePowerUp = false;
                    CollectedPowerUp = null;
                }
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

            if (IsTimeBased(CollectedPowerUp.Value))
            {
                if (!HaveActivePowerUp)
                {
                    // Activate the power-up
                    _powerUpActivationTime = currentTime;
                    HaveActivePowerUp = true;
                    return CollectedPowerUp;
                }
                else
                {
                    // Power-up is already active
                    return null;
                }
            }

            if (IsUsesBased(CollectedPowerUp.Value))
            {
                // Assumption: _powerUpUsesLeft > 0 
                _powerUpUsesLeft--;

                if (_powerUpUsesLeft <= 0)
                {
                    Debug.Assert(_powerUpUsesLeft == 0);

                    // Power-up has been used up
                    HaveActivePowerUp = false;
                    CollectedPowerUp = null;
                }
                return CollectedPowerUp;
            }

            return null;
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
        public bool CollectPowerUp(PowerUp powerUp)
        {
            if (CollectedPowerUp == null)
            {
                CollectedPowerUp = powerUp;
                return true;
            }
            return false;
        }

        /**
         * Returns whether the given power-up is time-based.
         */
        public static bool IsTimeBased(PowerUp powerUp)
        {
            switch (powerUp)
            {
                case PowerUp.Speed:
                    return true;
                default:
                    return false;
            }
        }

        /**
         * Returns for a given power-up the duration of the power-up.
         */
        public static float GetEffectDuration(PowerUp powerUp)
        {
            var config = ConfigurationManager.GetConfig();
            switch (powerUp)
            {
                case PowerUp.Speed:
                    return config.PowerUp.Speed.Duration;
                default:
                    throw new System.Exception("Power-up is not time-based.");
            }
        }

        /**
         * Returns whether the given power-up is uses-based.
         */
        public static bool IsUsesBased(PowerUp powerUp)
        {
            switch (powerUp)
            {
                default:
                    return false;
            }
        }

        /**
         * Returns for a given power-up the number of uses of the power-up.
         */
        public static float GetNumberOfUses(PowerUp powerUp)
        {
            var config = ConfigurationManager.GetConfig();
            switch (powerUp)
            {
                default:
                    throw new System.Exception("Power-up is not uses-based.");
            }
        }
    }
}
