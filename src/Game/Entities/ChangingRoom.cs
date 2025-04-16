using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ChangingRoom : InteractiveBuilding
    {
        private Texture2D texture { get; set; }

        public ChangingRoom(GameLabGame game, int squareX, int squareY, int width, int height) 
            : base(game, squareX, squareY, width, height)
        {
            texture = Art.ChangingRoom;
        }

        public override void Update(GameTime gameTime)
        {
            // Do nothing
        }

        public override void Draw(GameTime gameTime, SpriteBatchWrapper spriteBatch)
        {
            base.Draw(spriteBatch, texture);
            base.DrawLabel(spriteBatch, "Change character");
        }
    }
}

