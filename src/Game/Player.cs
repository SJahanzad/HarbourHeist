using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class Player
    {
        // Player's current velocity
        private float _velocity = 400;

        // Player's texture
        private Texture2D _texture;
        // Hitbox radius
        private float _radius = (int)(50 * GameLabGame.GlobalScale);

        // Player's index (used for gamepad input)
        private PlayerIndex _playerIndex;
        private IPlayerInputWrapper _playerInput;

        // Current location of the player
        public Vector2 Location { get; set; }

        // Team the player is a member of
        public Team Team { get; }

        // Player inventory
        public Item[] Inventory { get; } = new Item[3];

        /**
         * Create a new player
         */
        public Player(PlayerIndex playerIndex, Team team)
        {
            Location = new Vector2(_radius, _radius);
            _playerIndex = playerIndex;

            Team = team;
            team.AddPlayer(this);

            for (int i = 0; i < Inventory.Length; i++)
            {
                Inventory[i] = Item.None;
            }
        }

        /**
         * Initialize the player.
         * Needs to be called in the GameLabGame.Initialize method.
         */
        public void Initialize(GraphicsDevice graphics)
        {
            // TODO: Load texture in a LoadContent function
            _texture = Utils.CreateCircleTexture(graphics, (int)_radius, Color.Red);
            _playerInput = new KeyboardInputWrapper();
        }

        /**
         * Update the player.
         * Needs to be called in the GameLabGame.Update method.
         */
        public void Update(GameLabGame game, GameTime gameTime)
        {
            _playerInput.Update();

            this.UpdateLocation(game, gameTime);
        }

        /**
         * Draw the player.
         * Needs to be called in the GameLabGame.Draw method.
         */
        public void Draw(SpriteBatchWrapper spriteBatch)
        {
            spriteBatch.Draw(
                _texture, 
                new Vector2(
                    Location.X - _radius, 
                    Location.Y - _radius
                ), 
                Color.White
            );
        }

        /** 
         * Draw the player's inventory.
         */
        public void DrawInventory(SpriteBatchWrapper spriteBatch, Vector2 location)
        {
            for (int i = 0; i < Inventory.Length; i++)
            {
                ItemDrawer.Draw(
                    spriteBatch, 
                    Inventory[i], 
                    location +new Vector2(_radius * i, 0)
                );
            }
        }

        /**
         * Move the player based on the gamepad input.
         */
        private void UpdateLocation(GameLabGame game, GameTime gameTime)
        {
            Vector2 delta = _playerInput.MovementDirection;
            
            // Normalize delta
            if (delta.LengthSquared() > 0)
            {
                delta.Normalize();
            }
            
            // Scale delta by velocity
            delta *= _velocity * (float) gameTime.ElapsedGameTime.TotalSeconds;

            Vector2 offsetX = new Vector2(_radius, 0);
            Vector2 offsetY = new Vector2(0, _radius);

            // Calculate where to move to
            delta = ClipDelta(game, Location, delta);

            // Update location
            Location += delta;
        }

        /**
         * Clip player movement to prevent the player from moving through walls.
         */
        private Vector2 ClipDelta(GameLabGame game, Vector2 location, Vector2 delta)
        {
            int squareX = (int)(location.X / game.SquareSize);
            int squareY = (int)(location.Y / game.SquareSize);

            // Check collisions with edges
            if (squareX + 1 >= game.Map.GetLength(1) || game.Map[squareY, squareX + 1].Solid)
            {
                delta.X = Math.Min(delta.X, game.SquareSize - (location.X % game.SquareSize) - _radius);
            }
            if (squareX - 1 < 0 || game.Map[squareY, squareX - 1].Solid)
            {
                delta.X = Math.Max(delta.X, -(location.X % game.SquareSize) + _radius);
            }

            if (squareY + 1 >= game.Map.GetLength(0) || game.Map[squareY + 1, squareX].Solid)
            {
                delta.Y = Math.Min(delta.Y, game.SquareSize - (location.Y % game.SquareSize) - _radius);
            }
            if (squareY - 1 < 0 || game.Map[squareY - 1, squareX].Solid)
            {
                delta.Y = Math.Max(delta.Y, -(location.Y % game.SquareSize) + _radius);
            }

            // Check collisions with corners
            for (int deltaX = -1; deltaX <= 1; deltaX += 2)
            {
                for (int deltaY = -1; deltaY <= 1; deltaY += 2)
                {
                    // Check whether neighbour in direction deltaX, deltaY is solid
                    if (
                            squareX + deltaX >= game.Map.GetLength(1) ||
                            squareX + deltaX < 0 ||
                            squareY + deltaY >= game.Map.GetLength(0) ||
                            squareY + deltaY < 0 ||
                            game.Map[squareY + deltaY, squareX + deltaX].Solid
                       )
                    {
                        Vector2 corner = new Vector2(
                            (squareX + Math.Max(0, deltaX)) * game.SquareSize,
                            (squareY + Math.Max(0, deltaY)) * game.SquareSize
                        );


                        // Check whether there is a collision with the corner
                        if (Vector2.Distance(location + delta, corner) < _radius)
                        {
                            Vector2 locationToCorner = corner - location;
                            locationToCorner.Normalize();

                            // Tangent to circle around corner with which we are colliding
                            Vector2 tangent = new Vector2(-locationToCorner.Y, locationToCorner.X);
                            tangent.Normalize();

                            float distanceToCollision = Vector2.Distance(location, corner) - _radius;

                            delta = locationToCorner * distanceToCollision + tangent * Vector2.Dot(delta, tangent);
                        }
                    }
                }


            }

            return delta;
        }

    }
}
