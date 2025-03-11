using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class ItemSourceBuilding : InteractiveBuilding
    {
        public Item Item { get; }

        // Record when players started picking up an item
        private Dictionary<Player, double> _playerPickUpStarts;

        public ItemSourceBuilding(int squareX, int squareY, int width, int height, Item item) 
            : base(squareX, squareY, width, height)
        {
            Item = item;
            _playerPickUpStarts = new Dictionary<Player, double>();
        }

        public override void LoadContent(GameLabGame game)
        {
            _texture = Utils.CreateRectangleTexture(
                game.GraphicsDevice,
                game.SquareSize,
                game.SquareSize,
                Color.Blue
            );
            _focusedTexture = Utils.CreateRectangleTexture(
                game.GraphicsDevice,
                game.SquareSize,
                game.SquareSize,
                Color.MediumSlateBlue
            );
        }

        // public bool StartPickUp(GameTime game, Player p)
        // {
        //     // Save current time in _playerPickUpStarts  
        //     _playerPickUpStarts[p] = game.TotalGameTime.TotalMilliseconds;
        // }
        //
        // public bool StopPickUp(Player p)
        // {
        //     // Remove player from _playerPickUpStarts
        //     return _playerPickUpStarts.Remove(p);
        // }
        //
        
        public override void Update(GameTime gameTime, GameLabGame game)
        {
            throw new System.NotImplementedException();
        }
    }
}
