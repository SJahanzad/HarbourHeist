using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    
    public class InventoryUnionAnimation : Animation
    {
        public Item Item { get; set; }
        public Player TargetPlayer { get; set; }
        public Player SourcePlayer { get; private set; }
        private Vector2 Position { get; set; }
        private float MoveSpeed = 200f;

        public InventoryUnionAnimation(Player sourcePlayer, Player targetPlayer, Item item)
        {
            SourcePlayer = sourcePlayer;
            TargetPlayer = targetPlayer;
            Item = item;
            Position = new Vector2(
                SourcePlayer.Position.X,
                SourcePlayer.Position.Y - Constants.TileSize/2
            );
        }

        public override void Update(GameTime gameTime)
        {
            Vector2 targetPosition = new Vector2(
                TargetPlayer.Position.X,
                TargetPlayer.Position.Y - Constants.TileSize/2
            );
            Vector2 direction = targetPosition - Position;
            if (direction.Length() < 1.5f)
            {
                TargetPlayer.GiveItem(gameTime, Item);
                Finished = true;
            }
            direction.Normalize();
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Position += direction * MoveSpeed * deltaTime;
        }

        public override void Draw(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            ItemDrawer.Draw(spriteBatch, Item, Position);
            DrawShadow(spriteBatch);
            
        }

        private void DrawShadow(SpriteBatchWrapper spriteBatch)
        {
            spriteBatch.Draw(
                Art.Shadow,
                Position - new Vector2(Constants.TileSize/2, 0),
                Color.White,
                layer: LayerManager.GetEntityLayer(Position)-0.01f
            );
        }
    }
}