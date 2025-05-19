using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class TutorialBottleBuilding : InteractiveBuilding
    {
        private Texture2D texture { get; set; }
        public BottleType BottleType { get; set; }

        public TutorialBottleBuilding(GameLabGame game, int squareX, int squareY, int width, int height, BottleType bottleType) 
            : base(game, squareX, squareY, width, height)
        {
            texture = Art.TutorialBottleBuilding;
            BottleType = bottleType;
        }

        public override void Update(GameTime gameTime)
        {
            // Do nothing
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch, bool drawFlags = true)
        {
            base.Draw(spriteBatch, texture);
        }
    }

    public enum BottleType
    {
        Workshop,
        Powerup,
        Full,
        None
    }
}

