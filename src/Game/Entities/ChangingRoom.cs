using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ChangingRoom : InteractiveBuilding
    {
        private Texture2D texture { get; set; }

        public ChangingRoom(GameLabGame game, int squareX, int squareY) 
            : base(game, squareX, squareY, 1, 1)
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

