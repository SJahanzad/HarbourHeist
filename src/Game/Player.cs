using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    public class Player
    {
        // Default values (power-ups may temporarily change these values)
        private const float MAX_VELOCITY = 800;
        private const float ACCELERATION = 2400;
        private const float DECELERATION = 9600;

        private const float DASH_DURATION = 0.2f;
        private const float DASH_MAX_VELOCITY = 2000;
        private const float DASH_COOLDOWN = 1.0f;
        private const float DASH_ACCELERATION = 8000;
        private const float DASH_DECELERATION = 16000;


        // Player's current velocity
        private Vector2 _velocity;
        // Player max velocity (in pixels per second)
        private float _maxVelocity = MAX_VELOCITY;
        // Player acceleration
        private float _acceleration = ACCELERATION;
        // Player deceleration
        private float _deceleration = DECELERATION;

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

        // Manage dashing
        private float _dashStartTime = 0;

        /**
         * Create a new player
         */
        public Player(PlayerIndex playerIndex, Team team)
        {
            Location = new Vector2(_radius, _radius);
            _playerIndex = playerIndex;
            _velocity = Vector2.Zero;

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
            _playerInput = new GamePadWrapper(PlayerIndex.One);
        }

        /**
         * Update the player.
         * Needs to be called in the GameLabGame.Update method.
         */
        public void Update(GameLabGame game, GameTime gameTime)
        {
            _playerInput.Update();

            this.UpdateDash(gameTime);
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
         * Handle player's dashing.
         */
        private void UpdateDash(GameTime gameTime)
        {
            double totalSeconds = gameTime.TotalGameTime.TotalSeconds;

            // Start dashing
            if (_playerInput.DashPressed() && totalSeconds - _dashStartTime > DASH_COOLDOWN)
            {
                _dashStartTime = (float)gameTime.TotalGameTime.TotalSeconds;
                _acceleration = DASH_ACCELERATION;
                _maxVelocity = DASH_MAX_VELOCITY;
                _deceleration = DASH_DECELERATION;
            }
            // Stop dashing
            if (totalSeconds - _dashStartTime > DASH_DURATION)
            {
                _acceleration = ACCELERATION;
                _maxVelocity = MAX_VELOCITY;
                _deceleration = DECELERATION;
            }
        }

        /**
         * Move the player based on the gamepad input.
         */
        private void UpdateLocation(GameLabGame game, GameTime gameTime)
        {
            Vector2 direction = _playerInput.MovementDirection;

            // Only noramlise if the direction is greater than 1
            // Allows players to move slowly by only slightly tilting the stick
            if (direction.LengthSquared() > 1)
            {
                direction.Normalize();
            }
            
            if (direction.LengthSquared() > 0)
            {
                // Apply acceleration
                _velocity += _acceleration * direction * (float) gameTime.ElapsedGameTime.TotalSeconds;

                if (_velocity.LengthSquared() > _maxVelocity * _maxVelocity)
                {
                    _velocity.Normalize();
                    _velocity *= _maxVelocity;
                }
            } 

            // Compute deceleration
            float deltaVelocity = _deceleration * (float) gameTime.ElapsedGameTime.TotalSeconds;

            if (direction.X == 0)
            {
                
                // Decelerate X
                if (_velocity.X > deltaVelocity)
                {
                    _velocity.X -= deltaVelocity;
                }
                else if (_velocity.X < -deltaVelocity)
                {
                    // Negative velocity
                    _velocity.X += deltaVelocity;
                }
                else
                {
                    // Applying deceleration would overshoot 0
                    _velocity.X = 0;
                }
            }

            if (direction.Y == 0)
            {
                // Decelerate Y
                if (_velocity.Y > deltaVelocity)
                {
                    // Positive velocity
                    _velocity.Y -= deltaVelocity;
                }
                else if (_velocity.Y < -deltaVelocity)
                {
                    // Negative velocity
                    _velocity.Y += deltaVelocity;
                }
                else
                {
                    // Applying deceleration would overshoot 0
                    _velocity.Y = 0;
                }
            }

            
            // Scale delta by velocity
            Vector2 delta = _velocity * (float) gameTime.ElapsedGameTime.TotalSeconds;

            // Calculate where to move to
            delta = ClipDelta(game, Location, delta);

            if (gameTime.ElapsedGameTime.TotalSeconds > 0)
                _velocity = delta / (float) gameTime.ElapsedGameTime.TotalSeconds;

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
