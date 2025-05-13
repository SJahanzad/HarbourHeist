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
        public PowerUp CollectedPowerUp { get; private set; }

        // Used to track time-based power-ups (e.g. speed)
        private float _powerUpActivationTime;
        public float PickUpTime { get; set; }

        // Used to track the number of uses of a power-up (e.g. inventory union)
        public float PowerUpUsesLeft { get; set; }

        // Used for dynamically drawing powerup
        public float PercentRemaining { get; set; }
        public float LongRumbleDuration { get; set; }
        public float RumbleDuration { get; set; }
        public float SpeedDuration { get; set; }

        // Track whether the collected power-up is active
        // Time-based power-ups are active for a set duration
        // that starts when the player activates the power-up.
        // Uses-based power-ups are active until the player
        // uses up all the uses.
        public bool HaveActivePowerUp { get; private set; }

        public PowerUp ActivePowerUp
        {
            get
            {
                if (HaveActivePowerUp)
                {
                    return CollectedPowerUp;
                }
                else
                {
                    return PowerUp.None;
                }
            }
        }

        public PowerUpManager()
        {
            CollectedPowerUp = PowerUp.None;
            HaveActivePowerUp = false;
            RumbleDuration = ConfigurationManager.GetConfig().UI.RumbleDuration;
            LongRumbleDuration = ConfigurationManager.GetConfig().UI.LongRumbleDuration;
            SpeedDuration = ConfigurationManager.GetConfig().PowerUp.Speed.Duration;
        }

        /**
         * Update the power-up manager.
         * This should be called in the player's update method.
         */
        public void Update(GameTime gameTime)
        {
            if (CollectedPowerUp == PowerUp.None)
            {
                return;
            }

            var currentTime = (float)gameTime.TotalGameTime.TotalSeconds;

            // Handle time-based power-ups
            if (HaveActivePowerUp && PowerUpInfos.IsTimeBased(CollectedPowerUp))
            {
                var effectDuration = PowerUpInfos.GetEffectDuration(CollectedPowerUp);

                PercentRemaining = 1 - ((currentTime - _powerUpActivationTime) / effectDuration);

                // Check if the power-up has expired 
                if (currentTime - _powerUpActivationTime > effectDuration)
                {
                    RemovePowerUp();
                }
            }
        }

        /**
         * Activate/use the collected power-up.
         */
        public PowerUp UsePowerUp(GameTime gameTime)
        {
            if (CollectedPowerUp == PowerUp.None) return PowerUp.None;;

            var currentTime = (float) gameTime.TotalGameTime.TotalSeconds;

            if (PowerUpInfos.IsTimeBased(CollectedPowerUp))
            {
                if (HaveActivePowerUp) return PowerUp.None;;

                _powerUpActivationTime = currentTime;
                HaveActivePowerUp = true;
                
                return CollectedPowerUp;
            }

            if (PowerUpInfos.IsUsesBased(CollectedPowerUp))
            {
                // Assumption: _powerUpUsesLeft > 0 
                PowerUpUsesLeft--;
                var result = CollectedPowerUp;
                PercentRemaining = PowerUpUsesLeft / PowerUpInfos.GetNumberOfUses(CollectedPowerUp);

                if (PowerUpUsesLeft <= 0)
                {
                    Debug.Assert(PowerUpUsesLeft == 0);
                    RemovePowerUp();
                }
                
                return result;
            }

            return PowerUp.None;
        }

        // handle all building independent powerups
        // builiding dependent handlers below
        public void PossiblyUsePowerUp(GameTime gameTime, bool powerUpPressed, Player player, GameLabGame game, Item itemSelected, IPlayerInputWrapper playerInput) {
            if (powerUpPressed)
            {
                if (this.CollectedPowerUp == PowerUp.InventoryUnion)
                {
                    UseInventoryUnionPowerUp(player, game, itemSelected, playerInput, gameTime);
                }
                else if (this.CollectedPowerUp == PowerUp.ItemWildcard)
                {
                    // it cannot be used now, RUMBLE
                    // (otherwise it would have been used before due to the ordering of update calls)
                    playerInput.Rumble(gameTime, RumbleDuration); 
                }
                else if (this.CollectedPowerUp == PowerUp.ItemDestroy)
                {
                    UseDestroyPowerUp(player, game, gameTime, playerInput);
                }
                else if (this.CollectedPowerUp == PowerUp.Brawl)
                {
                    UseBrawlPowerUp(player, game, gameTime);
                }
                else if (this.CollectedPowerUp == PowerUp.Stealing)
                {
                    UseStealingPowerUp(gameTime, player, game, playerInput);
                }
                else if (this.CollectedPowerUp == PowerUp.Speed)
                {
                    SpeedAnimation anim = new(player, gameTime, SpeedDuration);
                    game.CurrentMapManager.AnimationManager.Animations.Add(anim);
                    var powerUpUsed = this.UsePowerUp(gameTime);
                    PlayPowerUpSound(PowerUp.Speed, game, player.Position.X);
                }
            }
        }

        public void PossiblyUseItemWildCard(GameTime gameTime, bool powerUpPressed, Workshop workshop, Player player, GameLabGame game) {
            // handle wildcard powerup
            if (powerUpPressed && this.CollectedPowerUp == PowerUp.ItemWildcard)
            {
                this.UsePowerUp(gameTime);

                // workshop.DropOff(gameTime, this, Inventory[_inventoryIndex]);
                bool droppedOff = workshop.AcceptItemWildcard(gameTime, player);
                if (droppedOff)
                {
                    player.PlayerSound("itemDrop");
                    PlayPowerUpSound(PowerUp.ItemWildcard, game, player.Position.X); 
                }
            }
        }

        public void PossiblyUseStealReadyItem(GameTime gameTime, bool powerUpPressed, Workshop workshop, Player player, GameLabGame game) {
            if (powerUpPressed && this.CollectedPowerUp == PowerUp.StealReadyItem)
            {
                this.UsePowerUp(gameTime);
                workshop.SwitchReadyItem(gameTime, player);
                PlayPowerUpSound(PowerUp.StealReadyItem, game, player.Position.X); 
            }
        }


        public void UseInventoryUnionPowerUp(Player player, GameLabGame game, Item itemSelected, IPlayerInputWrapper playerInput, GameTime gameTime)
        {
            if(itemSelected == Item.None)
            {
                playerInput.Rumble(gameTime, RumbleDuration);
                return;
            }

            InventoryUnionAnimation anim = new(player, player.Team.GetTeamMate(player), itemSelected);
            game.CurrentMapManager.AnimationManager.Animations.Add(anim);
            player.PowerUpManager.UsePowerUp(gameTime);
            player.RemoveSelectedItem();
            PlayPowerUpSound(PowerUp.InventoryUnion, game, player.Position.X);
        }

        public void UseDestroyPowerUp(Player player, GameLabGame game, GameTime gameTime, IPlayerInputWrapper playerInput)
        {
            // select random pirate from opposing team
            Random random = new Random();
            int randomizeOpponent = random.Next(0, 1); 
            for (int i = 0; i < 4; i++) {
                if (player.Team != game.Players[i].Team) {
                    if(game.Players[(i + randomizeOpponent)].DestroyRandomItem()) { // oponent 1
                        player.PowerUpManager.UsePowerUp(gameTime);
                        PlayPowerUpSound(PowerUp.ItemDestroy, game, player.Position.X); 
                    }
                    else if(game.Players[i].DestroyRandomItem()) // opponent 2
                    { 
                        player.PowerUpManager.UsePowerUp(gameTime);
                        PlayPowerUpSound(PowerUp.ItemDestroy, game, player.Position.X); 
                    }
                    else { // cannot destroy item right now
                        playerInput.Rumble(gameTime, RumbleDuration);
                    }
                }
            }
        }

        public void UseBrawlPowerUp(Player player, GameLabGame game, GameTime gameTime) {
            double minDistance = 1000000;
            Player closestPlayer = null;
            foreach (Player p in game.Players) {
                if (p.Team != player.Team) {
                    double distance = Vector2.Distance(player.Position / Constants.TileSize, p.Position / Constants.TileSize);
                    if (distance < minDistance) {
                        minDistance = distance;
                        closestPlayer = p;
                    }
                }
            }
            if (closestPlayer != null && minDistance <= 2) {
                closestPlayer.Stun(gameTime, 5);
                this.UsePowerUp(gameTime);
                PlayPowerUpSound(PowerUp.Brawl, game, player.Position.X); 
            }
        }

        public void UseStealingPowerUp(GameTime gameTime, Player player, GameLabGame game, IPlayerInputWrapper playerInput) {
            Random random = new Random();
            Team opponentTeam;
            if (player.Team.TeamNumber == 0) {
                opponentTeam = game.Team1;
            } else {
                opponentTeam = game.Team0;
            }
            var opponents = opponentTeam.Players;
            int randomizedOpponentIndex = random.Next(0, 1);
            Player randomizedOpponent = opponents[randomizedOpponentIndex];
            int itemIndex = randomizedOpponent.GetRandomItemIndex(random);
            if (itemIndex == -1) {
                randomizedOpponent = randomizedOpponent.Team.GetTeamMate(randomizedOpponent);
                itemIndex = randomizedOpponent.GetRandomItemIndex(random);
            }
            if (itemIndex != -1) {
                Item item = randomizedOpponent.Inventory[itemIndex];

                // TODO: remove adding the item from the animation file?
                InventoryUnionAnimation anim = new(randomizedOpponent, player, item);
                game.CurrentMapManager.AnimationManager.Animations.Add(anim);

                randomizedOpponent.RemoveItemByIndex(itemIndex);
                this.UsePowerUp(gameTime);
                PlayPowerUpSound(PowerUp.Stealing, game, player.Position.X);
            }
            else 
                playerInput.Rumble(gameTime, RumbleDuration);
        }

        // Remove the powerup
        public void RemovePowerUp()
        {
            HaveActivePowerUp = false;
            CollectedPowerUp = PowerUp.None;
        }

        /**
         * Returns whether the player can collect a power-up.
         */
        public bool CanCollectPowerUp() { 
            return CollectedPowerUp == PowerUp.None; 
        }

        /**
         * Collects a power-up.
         * Returns whether the power-up was collected.
         */
        public bool CollectPowerUp(PowerUp powerUp, GameTime gameTime)
        {
            if (CollectedPowerUp == PowerUp.None)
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

        public static void PlayPowerUpSound(PowerUp powerUp, GameLabGame game, float X) {
            string name = "";
            switch (powerUp) {
                case PowerUp.Speed:
                    name = "SpeedUpStart";
                    break;
                case PowerUp.InventoryUnion:
                    name = "InventoryUnion";
                    break;
                case PowerUp.ItemWildcard:
                    name = "ItemWildCard";
                    break;
                case PowerUp.StealReadyItem:
                    name = "StealReadyItem";
                    break;
                case PowerUp.Stealing:
                    name = "Stealing";
                    break;
                case PowerUp.ItemDestroy:
                    name = "DestroyItem";
                    break;
                case PowerUp.Brawl:
                    name = "BrawlerPunch";
                    break;
                default:
                    name = "PowerUpPickUp";
                    break;
            }
            SoundManager.PlaySound(name);
        }
    }
}
