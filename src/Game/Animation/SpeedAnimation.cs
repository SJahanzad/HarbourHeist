using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class SpeedAnimation : Animation
    {
        AnimatedSprite AnimatedSprite { get; set; }
        private Player AttachedPlayer { get; set; }

        public SpeedAnimation(Player attachedPlayer, GameTime gameTime, float duration)
        {
            
            AttachedPlayer = attachedPlayer;
            AnimatedSprite = new AnimatedSprite(Art.SpeedAnimation, "default");
            StartTime = (float)gameTime.TotalGameTime.TotalSeconds;
            LifeTime = duration;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (gameTime.TotalGameTime.TotalSeconds - StartTime > LifeTime) {
                SoundManager.PlaySound("SpeedUpOver");
            }

            AnimatedSprite.Update(gameTime);
        }

        public override void Draw(SpriteBatchWrapper spriteBatchWrapper, GameTime gameTime)
        {
            spriteBatchWrapper.DrawAnimated(
                AnimatedSprite,
                AttachedPlayer.Position - new Vector2(Constants.TileSize / 2, Constants.TileSize),
                0.9f //higher than player
            );
        }
    }
}
