namespace GameLab
{
    public enum PowerUp
    {
        None,
        Speed,
        InventoryUnion,
        ItemDestroy,
        ItemWildcard,
        StealReadyItem,
        Brawl,
        Stealing
    }

    public class PowerUpInfos
    {
        /**
         * Returns for a given time-based power-up the duration of the power-up.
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
         * Returns whether the given power-up is uses-based.
         */
        public static bool IsUsesBased(PowerUp powerUp)
        {
            switch (powerUp)
            {
                case PowerUp.InventoryUnion:
                    return true;
                case PowerUp.ItemDestroy:
                    return true;
                case PowerUp.ItemWildcard:
                    return true;
                case PowerUp.StealReadyItem:
                    return true;
                case PowerUp.Brawl:
                    return true;
                case PowerUp.Stealing:
                    return true;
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
                case PowerUp.InventoryUnion:
                    return config.PowerUp.InventoryUnion.Uses;
                case PowerUp.ItemDestroy:
                    return config.PowerUp.ItemDestroy.Uses;
                case PowerUp.ItemWildcard:
                    return config.PowerUp.ItemWildcard.Uses;
                case PowerUp.StealReadyItem:
                    return config.PowerUp.StealReadyItem.Uses;
                case PowerUp.Brawl:
                    return config.PowerUp.Brawl.Uses;
                case PowerUp.Stealing:
                    return config.PowerUp.Stealing.Uses;
                default:
                    throw new System.Exception("Power-up is not uses-based.");
            }
        }
    }
}
