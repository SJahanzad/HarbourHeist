using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Collections;
using MonoGame.Extended.Graphics;
using Physics = nkast.Aether.Physics2D.Common;

namespace GameLab
{
    public class NPC : MovingCharacter
    {
        protected override float MaxSpeed
        {
            get { return ConfigurationManager.GetConfig().NPC.MaxSpeed; }
        }

        protected override float MaxForce
        {
            get { return ConfigurationManager.GetConfig().NPC.MaxForce; }
        }

        protected override float HitboxRadius
        {
            get { return ConfigurationManager.GetConfig().NPC.HitboxRadius; }
        }

        protected override float CoefficientOfRestitution
        {
            get { return ConfigurationManager.GetConfig().NPC.CoefficientOfRestitution; }
        }

        protected override float StoppingTime
        {
            get { return ConfigurationManager.GetConfig().NPC.StoppingTime; }
        }

        protected override float Mass
        {
            get { return ConfigurationManager.GetConfig().NPC.Mass; }
        }

        private AnimatedSprite AnimatedSprite {get; set; }
        private AnimationState AnimationState { get; set; }
        private NPCPath _path;
        private Building[,] _map;
        private Vector2? _target;
        private Vector2? _futurePosition;
        private Vector2? _normalPoint;

        public NPC(GameLabGame game, Building[,] map) : base(game)
        {
            _map = map;
            AnimatedSprite = new AnimatedSprite(Art.NPC, "front");
            AnimationState = AnimationState.Idle;
        }


        private Dictionary<Tuple<int, int>, double> _distances = new Dictionary<Tuple<int, int>, double>();

        public void Update(GameTime gameTime)
        {
            if (_path == null || Vector2.DistanceSquared(PhysicsPosition, _path.End) < 0.5f)
            {
                ComputePath();
            }
            _target = null;

            // Vector2 nextStop;
            // _path.GetFront(out nextStop);

            // Vector2 direction = (nextStop - Location) / _maxVelocity;
            // Vector2 direction = (nextStop - Position) - (_velocity * (float) gameTime.ElapsedGameTime.TotalSeconds);


            // TODO: Make sure the NPC doesn't overshoot the target
            // and start moving back and forth
            // base.Update(gameTime, direction);

            // if ((Position - nextStop).LengthSquared() < HitboxRadius * HitboxRadius)
            // {
            //     _path.RemoveFromFront();
            // }

            var followForce = Follow(_path);
            _body.ApplyForce(Utils.ToPhysicsVector(followForce));

            // var avoidForce = AvoidCollisions();
            // _body.ApplyForce(Utils.ToPhysicsVector(avoidForce));

            UpdateAnimation(gameTime);
        }

        private void UpdateAnimation(GameTime gameTime)
        {
            if (Velocity == Vector2.Zero)
            {
                if (AnimationState != AnimationState.Idle)
                {
                    Utils.SetAnimationImmediate(AnimatedSprite, "idle", gameTime);
                    AnimationState = AnimationState.Idle;
                }
            }
            else if (Math.Abs(Velocity.X) >= Math.Abs(Velocity.Y))
            {
                if (Velocity.X > 0)
                {
                    if (AnimationState != AnimationState.WalkRight)
                    {
                        Utils.SetAnimationImmediate(AnimatedSprite, "right", gameTime);
                        AnimationState = AnimationState.WalkRight;
                    }
                }
                else
                {
                    if (AnimationState != AnimationState.WalkLeft)
                    {
                        Utils.SetAnimationImmediate(AnimatedSprite, "left", gameTime);
                        AnimationState = AnimationState.WalkLeft;
                    }
                }
            }
            else
            {
                if (Velocity.Y > 0)
                {
                    if (AnimationState != AnimationState.WalkDown)
                    {
                        Utils.SetAnimationImmediate(AnimatedSprite, "front", gameTime);
                        AnimationState = AnimationState.WalkDown;
                    }
                }
                else
                {
                    if (AnimationState != AnimationState.WalkUp)
                    {
                        Utils.SetAnimationImmediate(AnimatedSprite, "back", gameTime);
                        AnimationState = AnimationState.WalkUp;
                    }
                }
            }


            AnimatedSprite.Update(gameTime);
        }

        public Vector2 Follow(NPCPath path)
        {
            // Check if arriving at end of the path
            float arrivalDistance = 0.25f;
            if (Vector2.DistanceSquared(PhysicsPosition, path.End) < arrivalDistance * arrivalDistance)
            {
                _target = path.End;
                return Arrive(path.End);
            }

            // Get closest segment points
            var (
                closestProgress,
                closestIndex,
                closestSegment,
                closestNormalPoint
            ) = path.ClosestSegment(PhysicsPosition);

            // Check if NPC is on the path
            if (Vector2.DistanceSquared(closestNormalPoint, PhysicsPosition) > path.RadiusSquared)
            {
                // Move towards the closest normal point
                // System.Console.WriteLine("Moving towards closest normal point");
                _target = closestNormalPoint + closestSegment.Direction * 0.5f;
                return Seek(_target.Value);
            }

            // Make the NPC seek some point slightly ahead of the closest normal point on the
            // path

            // Walk toward MaxSpeed * deltaTime further along the path
            var distance = MaxSpeed * 1f;

            // Check if target is still on the path
            var targetSegment = closestSegment;
            var startPoint = closestNormalPoint;
            var targetSegmentIndex = closestIndex;
            var targetPoint = targetSegment.Start + targetSegment.Direction * distance;
            _futurePosition = targetPoint;

            while (!targetSegment.IsPointOnSegment(targetPoint))
            {
                if (targetSegmentIndex >= path.Segments.Count - 1)
                {
                    // Target is outside the path
                    targetPoint = path.End;
                    break;
                }

                targetSegment = path.Segments[++targetSegmentIndex];
                distance -= Vector2.Distance(startPoint, targetSegment.End);
                startPoint = targetSegment.Start;
                targetPoint = targetSegment.Start + targetSegment.Direction * distance;
            }

            _target = targetPoint;
            return Seek(_target.Value);
        }

        public Vector2 Follow4(NPCPath path)
        {
            // Check if arriving at end of the path
            float arrivalDistance = 0.25f;
            if (Vector2.DistanceSquared(PhysicsPosition, path.End) < arrivalDistance * arrivalDistance)
            {
                System.Console.WriteLine("Arriving at end of path");
                _target = path.End;
                return Arrive(path.End);
            }

            // Predict future position
            var futurePosition = PhysicsPosition + Velocity * 1f;
            _futurePosition = futurePosition;

            // Get closest segment points now and in future
            var (
                closestProgressCurr,
                closestIndexCurr,
                closestSegmentCurr,
                closestNormalPointCurr
            ) = path.ClosestSegment(PhysicsPosition);
            var (
                closestProgressFuture,
                closestIndexFuture,
                closestSegmentFuture,
                closestNormalPointFuture
            ) = path.ClosestSegment(futurePosition);

            // Check if the NPC is moving in the right direction along the path
            var progressCurr = closestIndexCurr + closestProgressCurr;
            var progressFuture = closestIndexFuture + closestProgressFuture;
            if (progressFuture > progressCurr)
            {
                // NPC is moving in the right direction along the path
                System.Console.WriteLine("Moving in the right direction");
                return Vector2.Zero;
                // return closestSegmentCurr.Direction * MaxForce;
            }

            // At this stage, we know that the NPC is moving in the wrong direction or not on the path

            // Check if NPC is on the path currently
            if (Vector2.DistanceSquared(closestNormalPointCurr, PhysicsPosition) < path.RadiusSquared)
            {
                // Move towards the closest normal point
                System.Console.WriteLine("Moving towards closest normal point");
                _target = closestNormalPointCurr + closestSegmentCurr.Direction * 0.5f;
                return Seek(_target.Value);
            }

            // NPC is on the path, but moving in the wrong direction
            System.Console.WriteLine("Changing direction");
            _target = closestNormalPointCurr + closestSegmentCurr.Direction * 0.5f;
            return Seek(_target.Value);
        }

        public Vector2 Follow3(NPCPath path)
        {
            float arrivalDistance = 0.25f;
            if (Vector2.DistanceSquared(PhysicsPosition, path.End) < arrivalDistance * arrivalDistance)
            {
                return Arrive(path.End);
            }

            var futurePosition = PhysicsPosition + Velocity * 1f;
            _futurePosition = futurePosition;

            var minSegmentDistSq = float.MaxValue;
            Vector2? closestNormalPoint = null;
            PathSegment closestSegment = null;
            
            foreach (var segment in path.Segments)
            {
                var (projCurr, onSegmentCurr, normalPointCurr) = segment.NormalPoint(PhysicsPosition);
                var (projFuture, onSegmentFuture, normalPointFuture) = segment.NormalPoint(futurePosition);

                if (!onSegmentFuture)
                {
                    continue;
                }

                if (
                    Vector2.DistanceSquared(normalPointFuture, futurePosition) <= path.Radius * path.Radius &&
                    projCurr > projFuture // Moving in the right direction along segment
                )
                {
                    // Stay the course
                    return Vector2.Zero;
                }

                var normalPoint = normalPointFuture;
                var distSq = Vector2.DistanceSquared(PhysicsPosition, normalPoint);

                if (closestNormalPoint == null || distSq <= minSegmentDistSq)
                {
                    // Line of sight check
                    bool visible = true;
                    _game.World.RayCast(
                        (fixture, point, normal, fraction) =>
                        {
                            // Handle intersection
                            visible = false;
                            return 0;
                        },
                        new Physics.Vector2(PhysicsPosition.X, PhysicsPosition.Y),
                        new Physics.Vector2(normalPoint.X, normalPoint.Y)
                    );

                    if (!visible)
                    {
                        continue;
                    }

                    minSegmentDistSq = distSq;
                    closestNormalPoint = normalPoint;
                    closestSegment = segment;
                    _normalPoint = normalPoint;
                }
            }

            if (closestNormalPoint == null)
            {
                // Find closest point on the path
                var closestPoint = path.ClosestPoint(PhysicsPosition);

                _target = closestPoint;
                return Seek(closestPoint);

            }
            else
            {
                var target = closestNormalPoint.Value + closestSegment.Direction * 0.5f;
                _target = target;
                return Seek(target);
            }
        }

        public Vector2 Follow2(NPCPath path)
        {
            float arrivalDistance = 0.25f;
            if (Vector2.DistanceSquared(PhysicsPosition, path.End) < arrivalDistance * arrivalDistance)
            {
                return Arrive(path.End);
            }

            var futurePosition = PhysicsPosition + Velocity * 1f;
            _futurePosition = futurePosition;
            var minSegmentDistSq = float.MaxValue;
            Vector2? closestNormalPoint = null;
            PathSegment closestSegment = null;

            foreach (var segment in path.Segments)
            {
                var (projCurr, onSegmentCurr, normalPointCurr) = segment.NormalPoint(PhysicsPosition);
                var (projFuture, onSegmentFuture, normalPointFuture) = segment.NormalPoint(futurePosition);

                // If normal point of current position is closer to end of segment 
                // than normal point of future position, 
                Vector2 normalPoint;
                bool onSegment;

                if (projCurr > projFuture)
                {
                    normalPoint = normalPointCurr;
                    onSegment = onSegmentCurr;
                }
                else
                {
                    normalPoint = normalPointFuture;
                    onSegment = onSegmentFuture;
                }


                // Do not follow this segment if the normal point is not on the segment
                if (!onSegment)
                {
                    continue;
                }


                var distSq = Vector2.DistanceSquared(PhysicsPosition, normalPoint);

                if (closestNormalPoint == null || distSq <= minSegmentDistSq)
                {
                    // Line of sight check
                    bool visible = true;
                    _game.World.RayCast(
                            (fixture, point, normal, fraction) =>
                            {
                                // Handle intersection
                                visible = false;
                                return 0;
                            },
                            new Physics.Vector2(PhysicsPosition.X, PhysicsPosition.Y),
                            new Physics.Vector2(normalPoint.X, normalPoint.Y)
                            );

                    if (!visible)
                    {
                        continue;
                    }

                    minSegmentDistSq = distSq;
                    closestNormalPoint = normalPoint;
                    closestSegment = segment;
                    _normalPoint = normalPoint;
                }
            }

            if (closestNormalPoint == null)
            {
                // Find closest point on the path
                var closestPoint = path.ClosestPoint(PhysicsPosition);

                _target = closestPoint;
                return Seek(closestPoint);

            }
            else
            {
                var target = closestNormalPoint.Value + closestSegment.Direction * 0.5f;
                _target = target;
                return Seek(target);
            }
        }

        /* 
         * Avoid collisions with buildings
         */
        public Vector2 AvoidCollisions()
        {
            // Raycast to next location, check if there is a collision
            // If there is a collision, apply a force to move away from the collision

            var futurePosition = PhysicsPosition + Velocity;

            Vector2 result = Vector2.Zero;
            _game.World.RayCast(
                (fixture, point, normal, fraction) =>
                {
                    // Handle intersection
                    var collisionPoint = new Vector2(point.X, point.Y);
                    var collisionNormal = new Vector2(normal.X, normal.Y);

                    // Calculate the reflection vector
                    var reflection = Vector2.Reflect(futurePosition - PhysicsPosition, collisionNormal);
                    result = reflection * HitboxRadius;
                    return 0;
                },
                new Physics.Vector2(PhysicsPosition.X, PhysicsPosition.Y),
                new Physics.Vector2(futurePosition.X, futurePosition.Y)
            );

            return result;

        }

        /* 
         * Seek the target position
         * @param target The target position to seek
         * @return The steering force to apply to the character
         */
        public Vector2 Seek(Vector2 target)
        {
            Vector2 desired = target - PhysicsPosition;
            desired = Utils.SetMagnitude(desired, MaxSpeed);

            Vector2 steer = desired - Velocity;
            steer = Utils.Limit(steer, MaxForce);

            // Apply steering force to the character
            return steer;
        }

        /* 
         * Arrive at the target position
         * @param target The target position to arrive at
         * @return The steering force to apply to the character
         */
        public Vector2 Arrive(Vector2 target)
        {
            Vector2 desired = target - PhysicsPosition;
            float distance = desired.Length();

            var slowDownDistance = HitboxRadius;
            if (distance < slowDownDistance)
            {
                var desiredSpeed = Utils.Map(
                    distance,
                    0,
                    slowDownDistance,
                    0,
                    MaxSpeed
                );
                desired = Utils.SetMagnitude(desired, desiredSpeed);
            }
            else
            {
                desired = Utils.SetMagnitude(desired, MaxSpeed);
            }

            var steer = Utils.Limit(desired - Velocity, MaxForce);
            return steer;
        }

        public void Draw(SpriteBatchWrapper spriteBatch)
        {
            spriteBatch.DrawAnimated(
                AnimatedSprite,
                new Vector2(
                    Position.X - Constants.TileSize / 2,
                    Position.Y - 2 * Constants.TileSize
                ),
                Vector2.One,
                Color.White,
                layer: LayerManager.GetEntityLayer(Position)
            );

            var config = ConfigurationManager.GetConfig().NPC;

            if (config.DebugMode)
            {
                // Draw distances
                foreach (var kvp in _distances)
                {
                    var coords = kvp.Key;
                    var distance = kvp.Value;

                    Vector2 position = SquareCoordsToLocation(coords.Item1, coords.Item2);
                    var distanceRounded = Math.Round(distance, 1);
                    spriteBatch.DrawString(
                        Art.Font,
                        distanceRounded.ToString(),
                        position,
                        Color.Black,
                        0.8f
                    );
                }

                // Draw current path
                if (_path != null)
                {
                    _path.Draw(spriteBatch);
                }

                if (_target != null)
                {
                    spriteBatch.DrawCircle(_target.Value * Constants.TileSize, 5, Color.Red);
                }

                if (_futurePosition != null)
                {
                    spriteBatch.DrawCircle(_futurePosition.Value * Constants.TileSize, 5, Color.Blue);
                }

                if (_normalPoint != null)
                {
                    spriteBatch.DrawCircle(_normalPoint.Value * Constants.TileSize, 5, Color.Green);
                }
            }
        }

        private void ComputePath()
        {
            // Compute current location
            int startX = (int)Position.X / Constants.TileSize;
            int startY = (int)Position.Y / Constants.TileSize;

            Tuple<int, int> start = new Tuple<int, int>(startX, startY);

            // Pick a target building
            Random random = new Random();
            int targetX = startX;
            int targetY = startY;

            do
            {
                // Avoid targets on the edge of the map
                targetX = random.Next(_map.GetLength(1) - 2) + 1;
                targetY = random.Next(_map.GetLength(0) - 2) + 1;
            }
            while (
                (targetX == startX && targetY == startY) ||
                _map[targetY, targetX].Solid
            );

            var target = new Tuple<int, int>(targetX, targetY);

            // Compute path using Dijkstra's algorithm
            var queue = new PriorityQueue<Tuple<int, int>, double>();

            var previous = new Dictionary<Tuple<int, int>, Tuple<int, int>>();
            var distance = new Dictionary<Tuple<int, int>, double>();

            // Initialize distances and previous nodes
            distance[start] = 0;
            queue.Enqueue(start, 0);

            // Dijkstra's algorithm
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                int currX = current.Item1;
                int currY = current.Item2;

                if (current.Equals(target))
                {
                    break;
                }

                for (int deltaX = -1; deltaX <= 1; deltaX++)
                {
                    for (int deltaY = -1; deltaY <= 1; deltaY++)
                    {
                        int neighbourX = currX + deltaX;
                        int neighbourY = currY + deltaY;

                        // Check whether neighbour in direction deltaX, deltaY is solid
                        if (
                            neighbourX >= _map.GetLength(1) ||
                            neighbourX < 0 ||
                            neighbourY >= _map.GetLength(0) ||
                            neighbourY < 0 ||
                            _map[neighbourY, neighbourX].Solid ||
                            (deltaX == 0 && deltaY == 0)
                        )
                        {
                            continue;
                        }

                        // If going diagonally, check whether the path is blocked
                        if (Math.Abs(deltaX) + Math.Abs(deltaY) == 2)
                        {
                            if (
                                _map[currY, neighbourX].Solid ||
                                _map[neighbourY, currX].Solid
                            )
                            {
                                continue;
                            }
                        }

                        var neighbour = new Tuple<int, int>(neighbourX, neighbourY);
                        double additionalCost = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);

                        double alt = distance[current] + additionalCost;

                        if (!distance.ContainsKey(neighbour) || alt < distance[neighbour])
                        {
                            queue.Enqueue(neighbour, alt);
                            previous[neighbour] = current;
                            distance[neighbour] = alt;
                        }
                    }

                }
            }

            _distances = distance;

            // Reconstruct path
            var points = new Deque<Vector2>();

            var curr = target;
            while (curr != start)
            {
                if (!previous.ContainsKey(curr))
                {
                    return;
                }

                var prev = previous[curr];
                points.AddToFront(new Vector2(curr.Item1 + 0.5f, curr.Item2 + 0.5f));
                curr = prev;
            }

            var pointsList = new List<Vector2>();
            foreach (var point in points)
            {
                pointsList.Add(point);
            }

            // TODO: Get radius from config
            _path = new NPCPath(pointsList, 0.5f);

        }

        private Vector2 SquareCoordsToLocation(int x, int y)
        {
            return new Vector2(
                x * Constants.TileSize + Constants.TileSize / 2,
                y * Constants.TileSize + Constants.TileSize / 2
            );
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
