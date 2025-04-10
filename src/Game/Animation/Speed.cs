using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;

namespace GameLab
{
    public class Speed : Animation
    {
        AnimatedSprite AnimatedSprite { get; set; }
        private Player AttachedPlayer { get; set; }
        private bool Active { get; set; }

        public Speed(
            Player attachedPlayer
        )
        {
            AttachedPlayer = attachedPlayer;
            AnimatedSprite = new AnimatedSprite(Art.SpeedAnimation, "default");
            Active = false;
        }

        public override void Update(GameTime gameTime)
        {
            AnimatedSprite.Update(gameTime);
        }

        public override void Draw(SpriteBatchWrapper spriteBatchWrapper, GameTime gameTime)
        {
            if(!Active || Finished) return;

            spriteBatchWrapper.DrawAnimated(
                AnimatedSprite,
                AttachedPlayer.Position - new Vector2(Constants.TileSize / 2, Constants.TileSize),
                Vector2.One,
                Color.White,
                0.9f //higher than player
            );
        }

        public void Start()
        {
            Active = true;
        }

        public void Stop()
        {
            Finished = true;
        }
    }
}
