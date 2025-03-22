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
        public Vector2 Location { get; set; }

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
            if (float.IsNaN(Location.X) || float.IsNaN(Location.Y) ||
                float.IsInfinity(Location.X) || float.IsInfinity(Location.Y))
            {
                Console.WriteLine("[BUG] Location became NaN or Infinity!");
                Console.WriteLine($"Velocity: {_velocity}, Delta: {delta}");
            }
        }

        /**
         * Clip player movement to prevent the player from moving through walls.
         */
        private Vector2 ClipDelta(Vector2 location, Vector2 delta)
        {
            int squareX = (int)(location.X / _game.SquareSize);
            int squareY = (int)(location.Y / _game.SquareSize);

            Console.WriteLine("location 1");
            Console.WriteLine(squareX);
            Console.WriteLine(squareY);

            Console.WriteLine(location);
            Console.WriteLine(delta);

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

            Console.WriteLine("location 2");
            Console.WriteLine(squareX);
            Console.WriteLine(squareY);

            Console.WriteLine(location);
            Console.WriteLine(delta);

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

            Console.WriteLine("location 3");
            Console.WriteLine(squareX);
            Console.WriteLine(squareY);

            Console.WriteLine(location);
            Console.WriteLine(delta);

            if (delta.LengthSquared() == 0)
            {
                return delta;
            }
            
            // Check collisions with other moving characters
            foreach (MovingCharacter player in _game.CollidingCharacters)
            {
                if (delta.LengthSquared() == 0) {
                    return delta;
                } else if (player != this)
                {
                    Vector2 deltaLoc = player.Location - Location;

                    float a = delta.LengthSquared();
                    float b = -2 * Vector2.Dot(delta, deltaLoc);
                    float radiusSum = HitboxRadius + player.HitboxRadius;
                    float c = deltaLoc.LengthSquared() - radiusSum * radiusSum;
                    
                    float discriminant = b * b - 4 * a * c;

                    if (discriminant < 0)
                    {
                        continue;
                    }

                    if(discriminant == 0){ Console.WriteLine("AIII");}



                    float t = (-b - (float) Math.Sqrt(discriminant)) / (2 * a);

                    if(float.IsNaN(t)){ 
                        Console.WriteLine("ai ai ai");
                        Console.WriteLine("a is " + a);
                        Console.WriteLine("b is " + b);
                        }

                    float margin = 0.01f;
                    if (t < 0 - margin || t > 1 + margin)
                    {
                        continue;
                    }

                    // Compute collisions point
                    var collisionPoint = Location + delta * t;

                    // Compute tangent to circle around collision point
                    var centerToCollision = collisionPoint - player.Location;
                    var tangent = new Vector2(-centerToCollision.Y, centerToCollision.X);

                    tangent.Normalize();

                    // Project delta onto tangent
                    var projection = Vector2.Dot(delta, tangent) * tangent;

                    // Compute new delta
                    delta = (collisionPoint - Location) + projection;              
                }
            }

            Console.WriteLine("location 4");
            Console.WriteLine(squareX);
            Console.WriteLine(squareY);

            Console.WriteLine(location);
            Console.WriteLine(delta);


            return delta;
        }
    }
}
