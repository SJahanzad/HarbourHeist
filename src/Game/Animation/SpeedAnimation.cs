using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class SpeedAnimation
    {
        AnimatedSprite AnimatedSprite { get; set; }
        private Player AttachedPlayer { get; set; }
        //private float StartTime { get; set; }
        private bool Active { get; set; }

        public SpeedAnimation(
            Player attachedPlayer
        )
        {
            AttachedPlayer = attachedPlayer;
            AnimatedSprite = new AnimatedSprite(Art.SpeedAnimation, "default");
            Active = false;
        }

        public void Start()
        {
            Active = true;
        }

        public void Stop()
        {
            Active = false;
        }

        public void Update(GameTime gameTime)
        {
            AnimatedSprite.Update(gameTime);
        }

        public void Draw(SpriteBatchWrapper spriteBatchWrapper, GameTime gameTime)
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
