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
            get
            {
                return Utils.ToVector2(_body.Position) * Constants.TileSize; 
            }
            set
            {
                _body.Position = Utils.ToPhysicsVector(value) / Constants.TileSize;
            }
        }

        // Position (in physics world units)
        public Vector2 PhysicsPosition
        {
            get
            {
                return Utils.ToVector2(_body.Position);
            }
            set
            {
                _body.Position = Utils.ToPhysicsVector(value);
            }
        }

        // Velocity
        public Vector2 Velocity
        {
            get
            {
                return Utils.ToVector2(_body.LinearVelocity);
            }
            set
            {
                _body.LinearVelocity = Utils.ToPhysicsVector(value);
            }
        }

        // Player body
        protected Body _body;

        /**
         * Constructor for the MovingCharacter class.
         */
        public MovingCharacter(GameLabGame game)
        {
            _game = game;
        }

        /**
         * Adds the character to the world at the specified position.
         * @param position The position to add the character to 
         * (in physics world units).
         */
        public void AddToWorld(Vector2 position)
        {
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

            // Apply steering force to the character
            _body.ApplyForce(steeringForce);


            // Cap the velocity
            var velocity = _body.LinearVelocity;
            if (_body.LinearVelocity.LengthSquared() > MaxSpeed * MaxSpeed)
            {
                var speed = velocity.Length();
                var newVelocity = velocity / speed * MaxSpeed;

                _body.ApplyLinearImpulse((newVelocity - velocity) * _body.Mass);

            }

            velocity = _body.LinearVelocity;

            // Deceleration
            if (steer.X == 0)
            {
                _body.LinearVelocity = new Physics.Vector2(velocity.X * StoppingTime, velocity.Y);
                velocity = _body.LinearVelocity;
            }
            if (steer.Y == 0)
            {
                _body.LinearVelocity = new Physics.Vector2(velocity.X, velocity.Y * StoppingTime);
                velocity = _body.LinearVelocity;
            }
        }
    }
}
