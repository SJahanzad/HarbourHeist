using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    
    public class GetPowerUpAnimation : Animation
    {
        public Texture2D PowerUpTexture { get; set; }
        public Vector2 TargetPosition { get; set; }
        public Player SourcePlayer { get; set; }
        private Vector2 Position { get; set; }
        private float MoveSpeed = 200f;

        public GetPowerUpAnimation(Player sourcePlayer, Vector2 sourcePosition, PowerUp powerUp)
        {
            SourcePlayer = sourcePlayer;
            TargetPosition = new Vector2(500, 500);
            Position = sourcePosition;

            switch(powerUp)
            {
                case PowerUp.InventoryUnion:
                    PowerUpTexture = Art.PowerUpInventoryUnion;
                    break;
                case PowerUp.Brawl:
                    PowerUpTexture = Art.PowerUpBrawler;
                    break;
                case PowerUp.ItemDestroy:
                    PowerUpTexture = Art.PowerUpItemDestroy;
                    break;
                case PowerUp.Stealing:
                    PowerUpTexture = Art.PowerUpStealing;
                    break;
                case PowerUp.StealReadyItem:
                    PowerUpTexture = Art.PowerUpStealReadyItem;
                    break;
                case PowerUp.ItemWildcard:
                    PowerUpTexture = Art.PowerUpItemWildcard;
                    break;  
                case PowerUp.Speed:
                    PowerUpTexture = Art.PowerUpSpeed;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(powerUp), powerUp, null);
            }
        }

        public override void Update(GameTime gameTime)
        {
            Vector2 direction = TargetPosition - Position;
            if (direction.Length() < 1.5f)
            {
                //TargetPlayer.GiveItem(gameTime, Item);
                Finished = true;
            }
            direction.Normalize();
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Position += direction * MoveSpeed * deltaTime;
        }

        public override void Draw(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            //ItemDrawer.Draw(spriteBatch, Item.Iron, Position);
            spriteBatch.Draw(
                PowerUpTexture,
                Position,
                Color.White,
                layer: LayerManager.GetEntityLayer(Position)
            );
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