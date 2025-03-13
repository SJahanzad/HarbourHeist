using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ItemSourceBuilding : InteractiveBuilding
    {
        public Item Item { get; }

        class Interaction
        {
            public enum InteractionStatus
            {
                Started,
                Finished,
                Cancelled
            }

            public Player Player { get; }
            public double StartTime { get; }
            public InteractionStatus Status { get; private set; }

            private double _lastContinueTime;

            public Interaction(Player player, double startTime)
            {
                Player = player;
                StartTime = startTime;
                Status = InteractionStatus.Started;
                _lastContinueTime = startTime;
            }

            public InteractionStatus Continue(GameTime gameTime)
            {
                double time = gameTime.TotalGameTime.TotalSeconds;
                var config = ConfigurationManager.GetConfig();

                if (time - _lastContinueTime > config.ItemSourceCancelThreshold)
                {
                    Status = InteractionStatus.Cancelled;
                }
                else if (time - StartTime > config.ItemSourcePickUpDuration)
                {
                    Status = InteractionStatus.Finished;
                }

                _lastContinueTime = time;
                return Status;
            }
        }

        // Record when players started picking up an item
        private Dictionary<Player, Interaction> _playerInteractions;

        public ItemSourceBuilding(
            GameLabGame game,
            int squareX,
            int squareY,
            int width,
            int height,
            Item item
        ) 
            : base(game, squareX, squareY, width, height)
        {
            Item = item;
            _playerInteractions = new Dictionary<Player, Interaction>();
        }


        public void Interact(GameTime gameTime, Player p)
        {
            // Check if player is already interacting
            if (_playerInteractions.ContainsKey(p))
            {
                // Continue interaction
                Interaction interaction = _playerInteractions[p];

                var status = interaction.Continue(gameTime);

                if (status == Interaction.InteractionStatus.Finished)
                {
                    // Handle this inside the player class
                    p.GiveItem(gameTime, Item);
                    _playerInteractions.Remove(p);
                } 
                else if (status == Interaction.InteractionStatus.Cancelled)
                {
                    _playerInteractions.Remove(p);
                } 
            }

            // If player is not interacting, start interaction
            // (Not else if because interaction might have been stopped in the previous block)
            if (!_playerInteractions.ContainsKey(p))
            {
                _playerInteractions[p] = new Interaction(p, gameTime.TotalGameTime.TotalSeconds);
            }
        }
        
        public override void Update(GameTime gameTime)
        {
            throw new System.NotImplementedException();
        }

        public override void Draw(
            SpriteBatchWrapper spriteBatch
        )
        {
            Texture2D texture = null;
            switch (Item)
            {
                case Item.Wood:
                    texture = Art.Lumberjack;
                    break;
                case Item.Iron:
                    texture = Art.Mine;
                    break;
                default:
                    throw new System.ArgumentOutOfRangeException(
                        "Cannot have item source building for item type " + Item
                    );
            }

            base.Draw(spriteBatch, texture);
        }
    }
}
