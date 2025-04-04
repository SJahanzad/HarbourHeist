using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Collections;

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

        public NPC(GameLabGame game, Vector2 location) : base(game, location)
        { }

        private Deque<Vector2> _path = new Deque<Vector2>();

        public void Update(GameTime gameTime)
        {
            if (_path.Count == 0)
            {
                ComputePath();
            }

            Vector2 nextStop;
            _path.GetFront(out nextStop);
            
            // Vector2 direction = (nextStop - Location) / _maxVelocity;
            // Vector2 direction = (nextStop - Position) - (_velocity * (float) gameTime.ElapsedGameTime.TotalSeconds);


            // TODO: Make sure the NPC doesn't overshoot the target
            // and start moving back and forth
            // base.Update(gameTime, direction);

            if ((Position - nextStop).LengthSquared() < HitboxRadius * HitboxRadius)
            {
                _path.RemoveFromFront();
            }
        }

        public void Draw(SpriteBatchWrapper spriteBatch)
        {
            spriteBatch.Draw(
                Art.NPC, 
                new Vector2(
                    Position.X - Art.NPC.Width / 2, 
                    Position.Y - Art.NPC.Height / 2
                ),
                Color.White);

            // if (
            //     _path.Count > 0
            // )
            // {
            //     Vector2 nextStop;
            //     _path.GetFront(out nextStop);
            //
            //     for (int i = 0; i < _path.Count - 1; i++)
            //     {
            //         spriteBatch.DrawString(
            //             Art.Arial,
            //             i.ToString(),
            //             _path[i],
            //             Color.White
            //         );
            //     }
            //
            //     spriteBatch.Draw(
            //         Utils.CreateCircleTexture(
            //             _game.GraphicsDevice,
            //             10,
            //             Color.Red
            //         ),
            //         new Vector2(
            //             nextStop.X - 5,
            //             nextStop.Y - 5
            //         ),
            //         Color.White,
            //         1.0f
            //     );
            // }
        }

        private void ComputePath()
        {
            // Compute current location
            int startX = (int) Position.X / Constants.TileSize;
            int startY = (int) Position.Y / Constants.TileSize;

            Tuple<int, int> start = new Tuple<int, int>(startX, startY);

            // Pick a target building
            Random random = new Random();
            int targetX = startX;
            int targetY = startY;

            do 
            {
                targetX = random.Next(_game.Map.GetLength(1));
                targetY = random.Next(_game.Map.GetLength(0));
            }
            while (
                (targetX == startX && targetY == startY) ||
                _game.Map[targetY, targetX].Solid
            );

            Tuple<int, int> target = new Tuple<int, int>(targetX, targetY);

            // Compute path using Dijkstra's algorithm
            var queue = new PriorityQueue<Tuple<int, int>, double>();

            // Indexed by tile y, then tile x
            var previous = new Tuple<int, int>[_game.Map.GetLength(0), _game.Map.GetLength(1)];
            var distance = new double[_game.Map.GetLength(0), _game.Map.GetLength(1)];

            // Initialize distances and previous nodes
            for (int i = 0; i < _game.Map.GetLength(0); i++)
            {
                for (int j = 0; j < _game.Map.GetLength(1); j++)
                {
                    if (i == startY && j == startX)
                    {
                        distance[i, j] = 0;
                    }
                    else
                    {
                        distance[i, j] = double.PositiveInfinity;
                        previous[i, j] = null;
                    }
                }
            }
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
                            neighbourX >= _game.Map.GetLength(1) ||
                            neighbourX < 0 ||
                            neighbourY >= _game.Map.GetLength(0) ||
                            neighbourY < 0 ||
                            _game.Map[neighbourY, neighbourX].Solid || 
                            (deltaX == 0 && deltaY == 0)
                        )
                        {
                            continue;
                        }

                        // If going diagonally, check whether the path is blocked
                        if (Math.Abs(deltaX) + Math.Abs(deltaY) == 2)
                        {
                            if (
                                _game.Map[currY, neighbourX].Solid ||
                                _game.Map[neighbourY, currX].Solid
                            )
                            {
                                continue;
                            }
                        }

                        Tuple<int, int> neighbour = new Tuple<int, int>(neighbourX, neighbourY);
                        double additionalCost = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);

                        double alt = distance[currY, currX] + additionalCost;

                        if (alt < distance[neighbourY, neighbourX])
                        {
                            queue.Enqueue(neighbour, alt);
                            previous[neighbourY, neighbourX] = current;
                            distance[neighbourY, neighbourX] = alt;
                        }

                    }

                }
            }

            // Reconstruct path
            _path.Clear();

            Tuple<int, int> curr = target;
            while (curr != start)
            {
                Tuple<int, int> prev = previous[curr.Item2, curr.Item1];

                _path.AddToFront(SquareCoordsToLocation(curr.Item1, curr.Item2));
                curr = prev;
            }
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
