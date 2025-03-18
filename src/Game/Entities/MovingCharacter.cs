using System;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public abstract class MovingCharacter
    {
        protected GameLabGame _game;

        // Character's current velocity
        protected Vector2 _velocity;
        // Character max velocity (in pixels per second)
        protected abstract float MaxVelocity { get; }
        // Character acceleration
        protected abstract float Acceleration { get; }
        // Character deceleration
        protected abstract float Deceleration { get; }

        // Hitbox radius
        protected abstract float HitboxRadius { get; }
        
        // Current location of the player
        public Vector2 Location { get; protected set; }

        /**
         * Constructor for the MovingCharacter class.
         */
        public MovingCharacter(GameLabGame game, Vector2 location)
        {
            _game = game;
            Location = location;
            _velocity = Vector2.Zero;
        }

        /**
         * Update the character's location based on the current velocity
         * and the direction the character is moving in.
         */
        public void UpdateLocation(GameTime gameTime, Vector2 direction)
        {
            // Only normalise if the direction is greater than 1
            // Allows players to move slowly by only slightly tilting the stick
            if (direction.LengthSquared() > 1)
            {
                direction.Normalize();
            }

            if (direction.LengthSquared() > 0)
            {
                // Apply acceleration
                _velocity += Acceleration * direction * (float) gameTime.ElapsedGameTime.TotalSeconds;

                if (_velocity.LengthSquared() > MaxVelocity * MaxVelocity)
                {
                    _velocity.Normalize();
                    _velocity *= MaxVelocity;
                }
            } 

            // Compute deceleration
            float deltaVelocity = Deceleration * (float) gameTime.ElapsedGameTime.TotalSeconds;

                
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
            delta = ClipDelta(Location, delta);

            if (gameTime.ElapsedGameTime.TotalSeconds > 0)
                _velocity = delta / (float) gameTime.ElapsedGameTime.TotalSeconds;


            // Update location
            Location += delta;
        }

        /**
         * Clip player movement to prevent the player from moving through walls.
         */
        private Vector2 ClipDelta(Vector2 location, Vector2 delta)
        {
            int squareX = (int)(location.X / _game.SquareSize);
            int squareY = (int)(location.Y / _game.SquareSize);

            // Check collisions with edges
            if (squareX + 1 >= _game.Map.GetLength(1) || _game.Map[squareY, squareX + 1].Solid)
            {
                delta.X = Math.Min(delta.X, _game.SquareSize - (location.X % _game.SquareSize) - HitboxRadius);
            }
            if (squareX - 1 < 0 || _game.Map[squareY, squareX - 1].Solid)
            {
                delta.X = Math.Max(delta.X, -(location.X % _game.SquareSize) + HitboxRadius);
            }

            if (squareY + 1 >= _game.Map.GetLength(0) || _game.Map[squareY + 1, squareX].Solid)
            {
                delta.Y = Math.Min(delta.Y, _game.SquareSize - (location.Y % _game.SquareSize) - HitboxRadius);
            }
            if (squareY - 1 < 0 || _game.Map[squareY - 1, squareX].Solid)
            {
                delta.Y = Math.Max(delta.Y, -(location.Y % _game.SquareSize) + HitboxRadius);
            }

            // Check collisions with corners
            for (int deltaX = -1; deltaX <= 1; deltaX += 2)
            {
                for (int deltaY = -1; deltaY <= 1; deltaY += 2)
                {
                    // Check whether neighbour in direction deltaX, deltaY is solid
                    if (
                            squareX + deltaX >= _game.Map.GetLength(1) ||
                            squareX + deltaX < 0 ||
                            squareY + deltaY >= _game.Map.GetLength(0) ||
                            squareY + deltaY < 0 ||
                            _game.Map[squareY + deltaY, squareX + deltaX].Solid
                       )
                    {
                        Vector2 corner = new Vector2(
                            (squareX + Math.Max(0, deltaX)) * _game.SquareSize,
                            (squareY + Math.Max(0, deltaY)) * _game.SquareSize
                        );


                        // Check whether there is a collision with the corner
                        if (Vector2.Distance(location + delta, corner) < HitboxRadius)
                        {
                            Vector2 locationToCorner = corner - location;
                            locationToCorner.Normalize();

                            // Tangent to circle around corner with which we are colliding
                            Vector2 tangent = new Vector2(-locationToCorner.Y, locationToCorner.X);
                            tangent.Normalize();

                            float distanceToCollision = Vector2.Distance(location, corner) - HitboxRadius;

                            delta = locationToCorner * distanceToCollision + tangent * Vector2.Dot(delta, tangent);
                        }
                    }
                }


            }

            return delta;
        }
    }
}
