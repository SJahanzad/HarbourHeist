using System;
using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Dynamics;
using Physics = nkast.Aether.Physics2D.Common;

namespace GameLab
{
    public abstract class MovingCharacter
    {
        protected GameLabGame _game;
        
        // Movement parameters
        protected abstract float MaxSpeed { get; }
        protected abstract float MaxForce { get; }
        protected abstract float CoefficientOfRestitution { get; }
        protected abstract float StoppingTime { get; }
        protected abstract float Mass { get; }

        // Hitbox radius
        protected abstract float HitboxRadius { get; }
        
        public Vector2 Position 
        { 
            get {
                Physics.Vector2 position = _body.Position;
                return new Vector2(position.X, position.Y);
            }
            set {
                Physics.Vector2 position = new Physics.Vector2(value.X, value.Y);
                _body.Position = position;
            }
        }

        // Player body
        private Body _body; 

        /**
         * Constructor for the MovingCharacter class.
         */
        public MovingCharacter(GameLabGame game, Vector2 position)
        {
            _game = game;
            
            _body = _game.World.CreateBody(
                new Physics.Vector2(position.X, position.Y),
                0, 
                BodyType.Dynamic
            );
            _body.Mass = Mass;

            Fixture fixture = _body.CreateRectangle(
                HitboxRadius * 2,
                HitboxRadius * 2,
                1f,
                new Physics.Vector2(0, 0)
            );
            fixture.Restitution = CoefficientOfRestitution;
        }

        public void Update(GameTime gameTime, Vector2 steer)
        {
            Physics.Vector2 steeringForce = new Physics.Vector2(steer.X, steer.Y) * MaxForce;
            System.Console.WriteLine($"Steering force: {steeringForce}");
            System.Console.WriteLine($"Velocity: {_body.LinearVelocity}");

            // Apply steering force to the character
            _body.ApplyForce(steeringForce);
            
            // Cap the velocity
            if (_body.LinearVelocity.LengthSquared() > MaxSpeed * MaxSpeed)
            {
                _body.LinearVelocity.Normalize();
                _body.LinearVelocity *= MaxSpeed;
            }

            var velocity = _body.LinearVelocity;
            // Deceleration
            if (steer.X == 0)
            {
                var stoppingForce = new Physics.Vector2(-velocity.X, 0) * _body.Mass / StoppingTime;
                _body.ApplyForce(stoppingForce);
            }
            if (steer.Y == 0)
            {
                var stoppingForce = new Physics.Vector2(0, -velocity.Y) * _body.Mass / StoppingTime;
                _body.ApplyForce(stoppingForce);
            }
        }
    }
}
