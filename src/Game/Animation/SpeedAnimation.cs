using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class SpeedAnimation : Animation
    {
        AnimatedSprite AnimatedSprite { get; set; }
        private Player AttachedPlayer { get; set; }

        public SpeedAnimation(
            Player attachedPlayer
        )
        {
            AttachedPlayer = attachedPlayer;
            AnimatedSprite = new AnimatedSprite(Art.SpeedAnimation, "default");
            Active = false;
        }

        public override void Start()
        {
            Active = true;
        }

        public override void Stop()
        {
            Active = false;
        }

        public override void Update(GameTime gameTime)
        {
            AnimatedSprite.Update(gameTime);
        }

        public override void Draw(SpriteBatchWrapper spriteBatchWrapper, GameTime gameTime)
        {
            if(!Active) return;

            spriteBatchWrapper.DrawAnimated(
                AnimatedSprite,
                AttachedPlayer.Position - new Vector2(Constants.TileSize / 2, Constants.TileSize),
                Vector2.One,
                Color.White
            );
        }
    }
}
