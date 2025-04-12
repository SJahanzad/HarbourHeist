using System;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public static class PowerUpUtils
    {
        public static void UseInventoryUnionPowerUp(Player player, GameLabGame game, Item itemSelected, IPlayerInputWrapper playerInput, GameTime gameTime)
        {
            var config = ConfigurationManager.GetConfig();
            if(itemSelected == Item.None)
            {
                playerInput.Rumble(gameTime, config.UI.RumbleDuration);
                return;
            }

            InventoryUnionAnimation anim = new(player, player.Team.GetTeamMate(player), itemSelected);
            game.CurrentMapManager.AnimationManager.Animations.Add(anim);
            player.PowerUpManager.UsePowerUp(gameTime);
            player.RemoveSelectedItem();
            player.PlayPowerUpSound(PowerUp.InventoryUnion);
        }

        public static void UseDestroyPowerUp(Player player, GameLabGame game, GameTime gameTime)
        {
            // select random pirate from opposing team
            Random random = new Random();
            int randomizeOpponent = random.Next(0, 1); 
            player.PowerUpManager.UsePowerUp(gameTime);
            for (int i = 0; i < 4; i++) {
                if (player.Team != game.Players[i].Team) {
                    if(!game.Players[(i + randomizeOpponent)].DestroyRandomItem()) {
                        game.Players[i].DestroyRandomItem(); //take other player if first didn't have items
                    }
                }
            }
            player.PlayPowerUpSound(PowerUp.ItemDestroy); 
        }
    }
}